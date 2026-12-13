using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class RubiksCubeHolder
{
    int[,] lFacesMatrices =
    {
        { Front, Back, Right, Left, Up, Down },
        { Back, Front, Left, Right, Up, Down },
        { Right, Left, Back, Front, Up, Down },
        { Left, Right, Front, Back, Up, Down },
        { Up, Down, Right, Left, Back, Front },
        { Down, Up, Right, Left, Front, Back }
    };

    string AffichageTemps(float temps0) //µs
    {
        long temps = (long)Math.Round(1_000_000 * temps0);
        string partieHeure = "", partieMin = "", partieSec = "", partieMilliSec = "", partieMicroSec = "";
        if (temps >= 3_600_000_000)
            partieHeure = $"{((temps/3_600_000_000))}h";
        if (temps%3_600_000_000 >= 60_000_000)
            partieMin= $"{(partieHeure == "" ? "" : " ")}{((temps%3_600_000_000)/60_000_000)}min";
        
        if (partieHeure == ""){
            if (temps%60_000_000 >= 1_000_000)
                partieSec = $"{(partieMin == "" ? "" : " ")}{((temps%60_000_000)/1_000_000)}s";
            if (partieMin == "")
            {
                if (temps % 1_000_000 >= 1_000)
                    partieMilliSec = $"{(partieSec == "" ? "" : " ")}{((temps%1_000_000)/1000)}ms";
                if (partieSec == "")
                    partieMicroSec = $"{(partieMilliSec == "" ? "" : " ")}{(temps%1000)}µs";
            }
        }
        return partieHeure + partieMin + partieSec + partieMilliSec + partieMicroSec;
    }

    public void CreerSolve()
    {
        int[] cubeInitial = CubeCubiesToCubeEtat(cubeCubies, dimensionCube);
        for (int i=0; i<lMouvementsAFaire2D.Count; i++)
        {
            List<(int, int, int)> lMouvements = lMouvementsAFaire2D[i].lMouvements;
            int iDebut = (i == 0 ? iMouvementEnCours : 0);
            for (int j=iDebut; j<lMouvements.Count; j++)
            {
                (int nbCouches, int coucheDepart, int lettre) = lMouvements[j];
                cubeInitial = MouvementCubeEssai(cubeInitial, nbCouches, coucheDepart, lettre, dimensionCube);
            }
        }
        (List<(int, int, int)>[] lMouvementsSolve2D, (string, float)[] lDt, _) = Solve(cubeInitial, dimensionCube);
        int nbMouvementsSolve = lMouvementsSolve2D.Select(lMouvements => lMouvements.Count).Sum();
        for (int i=0; i<lMouvementsSolve2D.Length; i++)
        {
            if (lMouvementsSolve2D[i] == null)
                continue;
            lMouvementsAFaire2D.Add((lDt[i].Item1, blocSolve, nbMouvementsSolve, lMouvementsSolve2D[i]));
        }
    }

    int[] CubeCubiesToCubeEtat(Cubie[] cube, int dimension)
    {
        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;
        int[] cubeEtat = new int[dimension * dimension * dimension * 6];
        Array.Fill(cubeEtat, -1);
        
        void ChargerCubie(int x, int y, int z)
        {
            for (int f = 0; f < 6; f++)
            {
                cubeEtat[x * ix + y * iy + z * iz + f] = cube[x * dimension * dimension + y * dimension + z].lStickers[f];
            }
        }

        for (int z = 0; z < dimension; z++)
        {
            for (int y = 0; y < dimension; y++)
            {
                if (dimension <= dimensionMaxCubeComplet || (z == 0 || z == dimension - 1))
                {
                    for (int x = 0; x < dimension; x++)
                    {
                        ChargerCubie(x, y, z);
                    }
                }
                else if (y < dimension - 1)
                {
                    ChargerCubie(0, dimension - 1 - y, z);
                    ChargerCubie(dimension - 1 - y, dimension - 1, z);
                    ChargerCubie(dimension - 1, y, z);
                    ChargerCubie(y, 0, z);
                }
                
            }
        }
        return cubeEtat;
    }

    (int, int[], List<(int, int, int)>) Heappop(List<(int score, int[], List<(int, int, int)>)> heap)
    {
        (int, int[], List<(int, int, int)>) premierElement = heap[0];
        (int, int[], List<(int, int, int)>) dernierElement = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);
        if (heap.Count > 0)
        {
            heap[0] = dernierElement;
            int i = 0;
            while (true)
            {
                int iFilsG = 2 * i + 1, iFilsD = 2 * i + 2, iMin = i;
                if (iFilsG < heap.Count && heap[iMin].score > heap[iFilsG].score)
                    iMin = iFilsG;
                if (iFilsD < heap.Count && heap[iMin].score > heap[iFilsD].score)
                    iMin = iFilsD;
                if (iMin == i)
                    break;
                (heap[i], heap[iMin]) = (heap[iMin], heap[i]);
                i = iMin;
            }
        }
        return premierElement;
    }

    void Heappush(List<(int score, int[], List<(int, int, int)>)> heap, (int, int[], List<(int, int, int)>) elementAjoute)
    {
        heap.Add(elementAjoute);
        int i = heap.Count - 1;
        while (i > 0)
        {
            int iParent = (i - 1) / 2;
            if (heap[iParent].score <= heap[i].score)
                break;
            (heap[i], heap[iParent]) = (heap[iParent], heap[i]);
            i = iParent;
        }
    }

    int[] MouvementCubeEssai(int[] cube, int nbCouches, int coucheDepart, int lettre, int dimension)
    {
        int[] nouveauCube = (int[])cube.Clone();

        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;

        int face = lMouvements[lettre].face;
        Vector3Int positionFace = lFacesPatron[face].positionFace * (dimension - 1);
        Vector3Int direction1Face = lFacesPatron[face].direction1Face;
        Vector3Int direction2Face = lFacesPatron[face].direction2Face;
        Vector3Int direction3Face = lFacesPatron[face].direction3Face;

        int[] lStickers = new int[6];
        int[] lChangements = ChangementFaces(lMouvements[lettre].typeRotation);
        
        void MAJ(int k, int j, int i)
        {
            Vector3Int position = positionFace + (i + coucheDepart) * direction1Face + j * direction2Face + k * direction3Face;
            Vector3Int nouvellePosition = NouvellePosition(lMouvements[lettre].typeRotation, position.x, position.y, position.z, dimension);
            for (int f = 0; f < 6; f++)
            {
                lStickers[f] = cube[position.x * ix + position.y * iy + position.z * iz + f];
            }
            for (int f = 0; f < 6; f++)
            {
                nouveauCube[nouvellePosition.x * ix + nouvellePosition.y * iy + nouvellePosition.z * iz + lChangements[f]] = lStickers[f];
            }
        }

        for (int i = 0; i < nbCouches; i++)
        {
            bool facePleine = (i + coucheDepart == 0 || i + coucheDepart == dimension - 1);
            for (int j = 0; j < dimension; j++)
            {
                if (dimension <= dimensionMaxCubeComplet || facePleine)
                {
                    for (int k = 0; k < dimension; k++)
                    {
                        MAJ(k, j, i);
                    }
                }
                else if (j < dimension - 1)
                {
                    MAJ(0, dimension - 1 - j, i);
                    MAJ(dimension - 1 - j, dimension - 1, i);
                    MAJ(dimension - 1, j, i);
                    MAJ(j, 0, i);
                }
            }
        }
        return nouveauCube;
    }

    (List<(int, int, int)>[], (string, float)[], Dictionary<string, float>) Solve(int[] cubeEtat, int dimension)
    {
        List<(int, int, int)>[] lMouvementsSolve2D;
        Dictionary<string, float> dicoDtRecherche = new() { { "Heap", 0 }, { "HashSet", 0 }, { "Cle", 0 }, { "Heuristique", 0 }, { "CopieLMouvements", 0 }, { "MouvementEssai", 0 } };
        (string, float)[] lDt;

        if (dimension == 1)//résoudre 1*1*1 avec Front = Bleu, Right = Red, Down = White
            (lMouvementsSolve2D, lDt) = Solve111(dicoDtRecherche, cubeEtat, dimension);
        else if (dimension == 2)
            (lMouvementsSolve2D, lDt) = Solve222(dicoDtRecherche, cubeEtat);
        else if (dimension == 3)
            (lMouvementsSolve2D, lDt) = Solve333(dicoDtRecherche, cubeEtat, dimension);
        else
            (lMouvementsSolve2D, lDt) = SolveNNN(dicoDtRecherche, cubeEtat, dimension);

        if (affichagesIntermediairesSolveur)
        {
            if (lMouvementsSolve2D.Length > 0)
                Debug.Log($"Solve du {dimension}x{dimension}x{dimension} en {lMouvementsSolve2D.Length} mouvements");
            else
                Debug.LogWarning($"Pas de solution au {dimension}x{dimension}x{dimension} ! (soit bug, soit déjà résolu)");
        }

        if (filtrageMouvements)
        {
            for (int i=0; i<lMouvementsSolve2D.Length; i++)
            {
                lMouvementsSolve2D[i] = FiltrageMouvements(lMouvementsSolve2D[i]);
            }
        }
        return (lMouvementsSolve2D, lDt, dicoDtRecherche);
    }

    (string, string, int[], long[], Dictionary<string, long>) TesterSolver()
    {
        float tempsDebutTestSolver = Time.realtimeSinceStartup;

        float tempsDebut;
        float sommeDtCreation = 0, sommeDtMelange = 0, sommeDtSolve = 0, sommeDtMouvementsSolve = 0, sommeDtDico = 0, sommeDtValidation = 0;
        Dictionary<string, float> dicoSommeDtSolve = new(), dicoSommeDtRechercheSolve = new();
        List<int> lNbMouvements = new();
        List<long> lTempsSolve = new();
        int score = 0;

        tempsDebut = Time.realtimeSinceStartup;
        CreerCube(creationForcee: true);
        sommeDtCreation += Time.realtimeSinceStartup - tempsDebut;

        int nbTestsSolverActu = -1;
        nbTestsMaxSolver = Math.Max(nbTestsSolver, nbTestsMaxSolver);
        for (nbTestsSolverActu = 0; (nbTestsSolverActu < nbTestsSolver || (Time.realtimeSinceStartup-tempsDebutTestSolver < nbSecondesMinTestSolver && nbTestsSolverActu < nbTestsMaxSolver)); nbTestsSolverActu++)
        {
            tempsDebut = Time.realtimeSinceStartup;
            int[] cubeInitial = CubeCubiesToCubeEtat(cubeCubies, dimensionCube);
            sommeDtCreation += Time.realtimeSinceStartup - tempsDebut;

            tempsDebut = Time.realtimeSinceStartup;
            foreach (var (nbCouches, coucheDepart, lettre) in MouvementsMelange(nbMouvementsMelange))
            {
                cubeInitial = MouvementCubeEssai(cubeInitial, nbCouches, coucheDepart, lettre, dimensionCube);
            }
            sommeDtMelange += Time.realtimeSinceStartup - tempsDebut;

            tempsDebut = Time.realtimeSinceStartup;
            (List<(int, int, int)>[] lMouvementsSolve2D, (string, float)[] lDtSolveTest, Dictionary<string, float> dicoDtRecherche) = Solve(cubeInitial, dimensionCube);
            float dtSolve = Time.realtimeSinceStartup - tempsDebut;
            sommeDtSolve += dtSolve;
            lNbMouvements.Add(lMouvementsSolve2D.Sum(lMouvements => lMouvements.Count));
            lTempsSolve.Add((long)(1_000_000 * dtSolve)); //µs

            tempsDebut = Time.realtimeSinceStartup;
            foreach (List<(int, int, int)> lMouvements in lMouvementsSolve2D)
            {
                foreach (var (nbCouches, coucheDepart, lettre) in lMouvements)
                {
                    cubeInitial = MouvementCubeEssai(cubeInitial, nbCouches, coucheDepart, lettre, dimensionCube);
                }
            }
            sommeDtMouvementsSolve += Time.realtimeSinceStartup - tempsDebut;

            tempsDebut = Time.realtimeSinceStartup;
            foreach ((string etape, float dt) in lDtSolveTest) //fait exprès que le 1er dt soit skip pour compenser le temps de compilation du JIT
            {
                if (dicoSommeDtSolve.ContainsKey(etape))
                    dicoSommeDtSolve[etape] += dt;
                else
                    dicoSommeDtSolve.Add(etape, dt);
            }
            foreach ((string cle, float dt) in dicoDtRecherche)
            {
                if (!dicoSommeDtRechercheSolve.ContainsKey(cle))
                    dicoSommeDtRechercheSolve.Add(cle, 0);
                dicoSommeDtRechercheSolve[cle] += dt;
            }
            sommeDtDico += Time.realtimeSinceStartup - tempsDebut;

            tempsDebut = Time.realtimeSinceStartup;
            int scoreHeuristique = HeuristiqueCube(cubeInitial, dimensionCube);
            bool resolu = scoreHeuristique == 0;
            score += (resolu ? 1 : 0);
            if (affichagesIntermediairesSolveur)
            {
                string texte = $"Test {nbTestsSolverActu}/{nbTestsSolver} : {(resolu ? "" : " pas")} resolu en {lNbMouvements[^1]} mouvements => score = {score} (scoreHeuristique {scoreHeuristique})";
                if (resolu)
                    Debug.Log(texte);
                else
                    Debug.LogWarning(texte);
            }
            sommeDtValidation += Time.realtimeSinceStartup - tempsDebut;
        }

        List<string> lDtEtapesSolve = new();
        foreach ((string etape, float dt) in dicoSommeDtSolve.OrderByDescending(x => x.Value))
        {
            lDtEtapesSolve.Add($"    - {etape} : {AffichageTemps(dt / nbTestsSolverActu)} ({Math.Round(100 * dt / sommeDtSolve, 2)}%)");
        }
        float sommeDtRecherche = 0;
        foreach ((string cle, float dt) in dicoSommeDtRechercheSolve)
        {
            sommeDtRecherche += dt;
        }
        if (sommeDtRecherche > 0)
        {
            lDtEtapesSolve.Add($"    - Dans les recherches {(modeExploration == ModesExplorations.A_Star ? "A*" : "IDA*")} :");
            foreach ((string cle, float dt) in dicoSommeDtRechercheSolve.OrderByDescending(x => x.Value))
            {
                lDtEtapesSolve.Add($"        - {cle} : {AffichageTemps(dt / nbTestsSolverActu)} ({Math.Round(100 * dt / sommeDtRecherche, 2)}%)");
            }
        }

        float dtMoyenCreation = sommeDtCreation / nbTestsSolverActu, dtMoyenMelange = sommeDtMelange / nbTestsSolverActu, dtMoyenSolve = sommeDtSolve / nbTestsSolverActu, dtMoyenMouvementsSolve = sommeDtMouvementsSolve / nbTestsSolverActu, dtMoyenDico = sommeDtDico / nbTestsSolverActu, dtMoyenValidation = sommeDtValidation / nbTestsSolverActu;
        float dtTotal = Time.realtimeSinceStartup - tempsDebutTestSolver;
        Dictionary<string, long> dicoDt = new(); //µs
        foreach ((string cle, float dt) in dicoSommeDtSolve)
            dicoDt.Add(cle, (long)(1_000_000 * dt / nbTestsSolverActu));
        foreach ((string cle, float dt) in dicoSommeDtRechercheSolve)
        {
            if (dt == 0)
                continue;
            dicoDt.Add(cle, (long)(1_000_000 * dt / nbTestsSolverActu));
        }
        dicoDt.Add("Total", (long)(1_000_000 * dtTotal / nbTestsSolverActu));
        dicoDt.Add("Creation", (long)(1_000_000 * dtMoyenCreation));
        dicoDt.Add("Melange", (long)(1_000_000 * dtMoyenMelange));
        dicoDt.Add("Solve", (long)(1_000_000 * dtMoyenSolve));
        dicoDt.Add("Mouvements Solve", (long)(1_000_000 * dtMoyenMouvementsSolve));
        dicoDt.Add("Dico", (long)(1_000_000 * dtMoyenDico));
        dicoDt.Add("Validation", (long)(1_000_000 * dtMoyenValidation));

        string texteAccuracy = $"Fin Test Solver : {nbTestsSolverActu} cubes {dimensionCube}x{dimensionCube}x{dimensionCube} résolus dans {100 * (float)score / nbTestsSolverActu}% dans tests en {AffichageTemps(dtTotal)} => {AffichageTemps(dtTotal/ nbTestsSolverActu)} / solve";
        string texteDt = $"- dtCreation : {AffichageTemps(dtMoyenCreation)} ({Math.Round(100 * sommeDtCreation / dtTotal, 2)}%)\n" +
                         $"- dtMelange : {AffichageTemps(dtMoyenMelange)} ({Math.Round(100 * sommeDtMelange / dtTotal, 2)}%)\n" +
                         $"- dtSolve : {AffichageTemps(dtMoyenSolve)} ({Math.Round(100 * sommeDtSolve / dtTotal, 2)}%)\n" +
                         $"{string.Join("\n", lDtEtapesSolve.ToArray())}\n" +
                         $"- dtMouvementsSolve : {AffichageTemps(dtMoyenMouvementsSolve)} ({Math.Round(100 * sommeDtMouvementsSolve / dtTotal, 2)}%)\n" +
                         $"- dtDico : {AffichageTemps(dtMoyenDico)} ({Math.Round(100 * sommeDtDico / dtTotal, 2)}%)\n" + 
                         $"- dtValidation : {AffichageTemps(dtMoyenValidation)} ({Math.Round(100 * sommeDtValidation / dtTotal, 2)}%)\n";
        Debug.Log(texteAccuracy);
        Debug.Log(texteDt);
        return (texteAccuracy, texteDt, lNbMouvements.ToArray(), lTempsSolve.ToArray(), dicoDt);
    }

    public void CreerTesterSolver()
    {
        (string texteAccuracy, string texteDt, int[] lNbMouvements, long[] lTempsSolve, Dictionary<string, long> dicoDt) = TesterSolver();
        (int, int[], long[], Dictionary<string, long>)[] lResultats = {(dimensionCube, lNbMouvements, lTempsSolve, dicoDt)};
        System.IO.File.WriteAllText(System.IO.Path.Combine(cheminEcriture, "lTextesAccuracy.txt"), texteAccuracy);
        System.IO.File.WriteAllText(System.IO.Path.Combine(cheminEcriture, "lTextesDt.txt"), texteDt);
        System.IO.File.WriteAllText(System.IO.Path.Combine(cheminEcriture, "lResultatsSolver.txt"), $"[{string.Join(",\n", lResultats.Select(x => $"[{x.Item1}, [{string.Join(", ", x.Item2)}], [{string.Join(", ", x.Item3)}], [{string.Join(", ", x.Item4.Select(pair => $"(\"{pair.Key}\", {pair.Value})"))}]]"))}]");
    #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
    #else
            Application.Quit();
    #endif
    }

    public void MegaTestSolver()
    {
        float tempsDebut = Time.realtimeSinceStartup;
        
        dimensionMaxMegaTestSolver = Math.Max(dimensionMinMegaTestSolver, dimensionMaxMegaTestSolver);
        int nbDimensionsMegaTestSolver = dimensionMaxMegaTestSolver-dimensionMinMegaTestSolver+1;
        string[] lTextesAccuracy = new string[nbDimensionsMegaTestSolver+1], lTextesDt = new string[nbDimensionsMegaTestSolver];
        (int, int[], long[], (string, long)[])[] lResultats = new (int, int[], long[], (string, long)[])[nbDimensionsMegaTestSolver];
        int dimensionCubeAvant = dimensionCube;
        for (int iDimension=0; iDimension<nbDimensionsMegaTestSolver; iDimension++)
        {
            int dimension = iDimension+dimensionMinMegaTestSolver;
            dimensionCube = dimension;
            (string texteAccuracy, string texteDt, int[] lNbMouvements, long[] lTempsSolve, Dictionary<string, long> dicoDt) = TesterSolver();
            lTextesAccuracy[iDimension] = texteAccuracy;
            lTextesDt[iDimension] = $"---- Dimension {dimension} :\n{texteDt}";
            lResultats[iDimension] = (dimension, lNbMouvements, lTempsSolve, dicoDt.Select(x => (x.Key, x.Value)).ToArray());
            System.IO.File.WriteAllText(System.IO.Path.Combine(cheminEcriture, "progression.txt"), $"dim {Math.Round(100f*(iDimension+1)/nbDimensionsMegaTestSolver, 2)}% ({dimension} | {dimensionMinMegaTestSolver} -> {dimensionMaxMegaTestSolver})\n\n\n{string.Join("\n\n\n", lTextesAccuracy)}");
        }
        float dtTotal = Time.realtimeSinceStartup-tempsDebut;
        lTextesAccuracy[nbDimensionsMegaTestSolver] = $"MegaTestSolver sur {nbDimensionsMegaTestSolver} dimensions ({dimensionMinMegaTestSolver} -> {dimensionMaxMegaTestSolver}) et {nbTestsSolver} solves / dimension (au minimum) en {AffichageTemps(dtTotal)}";
        dimensionCube = dimensionCubeAvant;
        Debug.Log(lTextesAccuracy[nbDimensionsMegaTestSolver]);
        System.IO.File.WriteAllText(System.IO.Path.Combine(cheminEcriture, "lTextesAccuracy.txt"), string.Join("\n\n\n", lTextesAccuracy));
        System.IO.File.WriteAllText(System.IO.Path.Combine(cheminEcriture, "lTextesDt.txt"), string.Join("\n\n\n", lTextesDt));
        System.IO.File.WriteAllText(System.IO.Path.Combine(cheminEcriture, "lResultatsSolver.txt"), $"[{string.Join(",\n\n\n", lResultats.Select(x => $"[{x.Item1}, \n[{string.Join(", ", x.Item2)}], \n[{string.Join(", ", x.Item3)}], \n[{string.Join(", ", x.Item4.Select(x => $"(\"{x.Item1}\", {x.Item2})"))}]]"))}]");
    #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
    #else
            Application.Quit();
    #endif
    }
};