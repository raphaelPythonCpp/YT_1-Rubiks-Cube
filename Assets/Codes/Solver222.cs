using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public partial class RubiksCubeHolder
{
    (List<(int, int, int)>[], (string, float)[]) Solve222(Dictionary<string, float> dicoDtRecherche, int[] cubeEtat)
    {
        List<(string, float)> lDt = new();
        List<List<(int, int, int)>> lMouvementsSolve2222D = new();

        float tempsDebut;

        if (solveParTable)
        {
            //Etape 1 : Mettre L-D-B en L-D-B avec la bonne orientation
            if (lMeilleursMouvements222 == null)
            {
                if (!File.Exists(cheminTable222))
                {
                    tempsDebut = Time.realtimeSinceStartup;
                    CreerTableOptimale222();
                    lMouvementsSolve2222D.Add(new());
                    lDt.Add(("Création Table 2x2x2", Time.realtimeSinceStartup - tempsDebut));
                }
                tempsDebut = Time.realtimeSinceStartup;
                using (BinaryReader reader = new(File.OpenRead(cheminTable222)))
                {
                    int nbEtats = reader.ReadInt32();
                    if (nbEtats == 3_674_160 + 24)
                    {
                        lMeilleursMouvements222 = new int[3_674_160 + 24];
                        for (int i = 0; i < nbEtats; i++)
                        {
                            lMeilleursMouvements222[i] = reader.ReadInt32();
                        }
                    }
                    else
                        Debug.LogError($"La table 222 a {nbEtats} / 3_674_184 états => résolution impossible !!");
                }
                lMouvementsSolve2222D.Add(new());
                lDt.Add(("Chargement Table 2x2x2", Time.realtimeSinceStartup - tempsDebut));
            }

            if (lMeilleursMouvements222 != null)
            {
                int etapeOrientation = 0, etapeSolve = 1;
                foreach (int etape in new int[] { etapeOrientation, etapeSolve })
                {
                    int nbCouches = (etape == etapeOrientation ? 2 : 1);
                    uint Index(int[] cube) => (etape == etapeOrientation ? IndexEtatOrientation222(cube) : IndexEtatSolve222(cube));
                    string nomEtape = (etape == etapeOrientation ? "Orientation Cube Par Table" : "Solve Cube Par Table");

                    tempsDebut = Time.realtimeSinceStartup;
                    uint cleEtat = Index(cubeEtat);

                    List<(int, int, int)> lMouvementSolve = new();

                    while (true)
                    {
                        int mouvement = lMeilleursMouvements222[cleEtat];
                        if (mouvement == RESOLU)
                            break;
                        cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, 0, mouvement, 2);
                        lMouvementSolve.Add((nbCouches, 0, mouvement));
                        cleEtat = Index(cubeEtat);
                    }
                    lMouvementsSolve2222D.Add(lMouvementSolve);
                    lDt.Add((nomEtape, Time.realtimeSinceStartup - tempsDebut));
                }
            }
        }
        else
        {
            tempsDebut = Time.realtimeSinceStartup;
            List<(int, int, int)> lMouvementsUtiles = new(), lRotationsUtiles = new(), lMouvementsRotationsUtiles = new();
            foreach ((int nbCouches, int coucheDepart, int lettre) in MouvementsAutorises(2))
            {
                if (lettre < X)
                    lMouvementsUtiles.Add((nbCouches, coucheDepart, lettre));
                else
                    lRotationsUtiles.Add((nbCouches, coucheDepart, lettre));
                lMouvementsRotationsUtiles.Add((nbCouches, coucheDepart, lettre));
            }
            lMouvementsSolve2222D.Add(new());
            lDt.Add(("Creation Mouvements", Time.realtimeSinceStartup - tempsDebut));

            bool passageAProchainEtape = true;

            tempsDebut = Time.realtimeSinceStartup;
            if (passageAProchainEtape)//Etape 1 : Couronne Blanche
            {
                List<(int, int, int)> lMouvementsEtape = SolveCoinsBlancs(cubeEtat, 2);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
                {
                    cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, 2);
                }
                lMouvementsSolve2222D.Add(lMouvementsEtape);
                bool etapeResolue = (solveSansCheck || HeuristiqueFace(cubeEtat, 2, CouleurDown, Down) == 0);
                passageAProchainEtape &= etapeResolue;
            }
            lDt.Add(("Face Blanche", Time.realtimeSinceStartup - tempsDebut));

            tempsDebut = Time.realtimeSinceStartup;
            if (passageAProchainEtape)//Etape 2 : Orientation Face Blanche
            {
                List<(int, int, int)> lMouvementsEtape = SolveOrientationCentreBlanc(cubeEtat, 2);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
                {
                    cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, 2);
                }
                lMouvementsSolve2222D.Add(lMouvementsEtape);
                bool etapeResolue = (solveSansCheck || HeuristiqueFaceEnBas(cubeEtat, 2) == 0);
                passageAProchainEtape &= etapeResolue;
            }
            lDt.Add(("Orientation Centre Blanc", Time.realtimeSinceStartup - tempsDebut));

            tempsDebut = Time.realtimeSinceStartup;
            if (passageAProchainEtape)//Etape 3 : Face Jaune
            {
                List<(int, int, int)> lMouvementsEtape = SolveOrientationCoinsJaune(cubeEtat, 2);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
                {
                    cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, 2);
                }
                lMouvementsSolve2222D.Add(lMouvementsEtape);
                bool etapeResolue = (solveSansCheck || HeuristiqueFace(cubeEtat, 2, dicoFaces[Color.yellow], Up) == 0);
                passageAProchainEtape &= etapeResolue;
            }
            lDt.Add(("Orientation Coins Jaunes", Time.realtimeSinceStartup - tempsDebut));

            tempsDebut = Time.realtimeSinceStartup;
            if (passageAProchainEtape)//Etape 4 : Couronne Jaune
            {
                List<(int, int, int)> lMouvementsEtape = SolveCouronneJaune222(cubeEtat, 2);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
                {
                    cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, 2);
                }
                lMouvementsSolve2222D.Add(lMouvementsEtape);
                bool etapeResolue = (solveSansCheck || HeuristiqueCouronneJauneEnHaut(cubeEtat, 2) == 0);
                passageAProchainEtape &= etapeResolue;
            }
            lDt.Add(("Placement Coins Jaunes", Time.realtimeSinceStartup - tempsDebut));

            tempsDebut = Time.realtimeSinceStartup;
            if (passageAProchainEtape)//Etape 5 : Cube
            {
                List<(int, int, int)> lMouvementsEtape = SolveOrientationCube(cubeEtat, 2);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
                {
                    cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, 2);
                }
                lMouvementsSolve2222D.Add(lMouvementsEtape);
                bool etapeResolue = (solveSansCheck || HeuristiqueCube(cubeEtat, 2) == 0);
                passageAProchainEtape &= etapeResolue;
            }
            lDt.Add(("Orientation Cube", Time.realtimeSinceStartup - tempsDebut));
        }

        return (lMouvementsSolve2222D.ToArray(), lDt.ToArray());
    }






    (int, int, int)[] lPositionsCoins222 =
    {
        (6 + Back,              6 + Left,             6 + Down),
        (Front,                 Left,                 Down),
        (24 + Front,            24 + Right,           24 + Down),
        (24 + 6 + Back,         24 + 6 + Right,       24 + 6 + Down),
        (12 + 6 + Back,         12 + 6 + Left,        12 + 6 + Up),
        (12 + Front,            12 + Left,            12 + Up),
        (24 + 12 + Front,       24 + 12 + Right,      24 + 12 + Up),
        (24 + 12 + 6 + Back,    24 + 12 + 6 + Right,  24 + 12 + 6 + Up)
    };
    HashSet<int>[] lCoins222 =
    {
        new() { Back, Left, Down },
        new() { Front, Left, Down },
        new() { Front, Right, Down },
        new() { Back, Right, Down },
        new() { Back, Left, Up },
        new() { Front, Left, Up },
        new() { Front, Right, Up },
        new() { Back, Right, Up }
    };
    int[] lFactoriels = { 1, 1, 2, 2 * 3, 2 * 3 * 4, 2 * 3 * 4 * 5, 2 * 3 * 4 * 5 * 6 };
    int[] lPuissances3 = { 1, 3, 9, 27, 81, 243, 729 };
    Dictionary<int, int> dicoMasques = new();
    int[] lMeilleursMouvements222 = null;
    string cheminTable222, cheminProgression222;

    uint IndexEtatOrientation222(int[] cube)
    {
        int masque = ((1 << Left) | (1 << Back) | (1 << Down));
        
        for (int i = 0; i < 8; i++)
        {
            (int i1, int i2, int i3) = lPositionsCoins222[i];
            (int c1, int c2, int c3) = (cube[i1], cube[i2], cube[i3]);
            if (masque == ((1 << c1) | (1 << c2) | (1 << c3)))
            {
                int orientation = (c1 == Up || c1 == Down ? 0 : c2 == Up || c2 == Down ? 1 : 2);
                return (uint)(3 * i + orientation);
            }
        }
        Debug.LogError($"On ne trouve pas d'index valide pour le cube {string.Join(" ", cube)} !");
        return uint.MaxValue;
    }
    uint IndexEtatSolve222(int[] cube)
    {
        //Suppose que L-D-B est déjà fixé
        if (dicoMasques.Count == 0)
        {
            for (int i = 0; i < 8; i++)
            {
                int masque = 0;
                foreach (int c in lCoins222[i])
                {
                    masque |= (1 << c);
                }
                dicoMasques.Add(masque, i);
            }
        }

        int[] lIndex = new int[7];
        int[] lOrientations = new int[7];
        for (int i=1; i<8; i++)
        {
            (int i1, int i2, int i3) = lPositionsCoins222[i];
            (int c1, int c2, int c3) = (cube[i1], cube[i2], cube[i3]);
            lOrientations[i - 1] = (c1 == Up || c1 == Down ? 0 : c2 == Up || c2 == Down ? 1 : 2);
            int masque = ((1 << c1) | (1 << c2) | (1 << c3));
            lIndex[i - 1] = dicoMasques[masque];
        }
        //Code de Lehmer
        uint cle = 0;
        for (int i=0; i<7; i++)
        {
            int index = lIndex[i];
            int nbIndexInferieurs = 0;
            for (int j=i+1; j<7; j++)
            {
                if (lIndex[j] < index)
                    nbIndexInferieurs++;
            }
            cle += (uint) (nbIndexInferieurs * lFactoriels[6-i]);
        }
        cle *= 3 * 3 * 3 * 3 * 3 * 3;
        for (int i=0; i<6; i++)
        {
            cle += (uint)(lOrientations[i] * lPuissances3[5 - i]);
        }
        return cle+24;
    }


    public void CreerTableOptimale222()
    {
        const int etapeOrientation = 0, etapeSolve = 1;
        int[] BFS(int etape, int[] cube0, int nbEtatsTheorique, bool ecriture, int[] lMeilleursMouvementsAvant = null)
        { 
            if (File.Exists(cheminProgression222))
                System.IO.File.WriteAllText(cheminProgression222, "");

            int[] lMeilleursMouvements = new int[nbEtatsTheorique]; //INCONNU : pas visité || RESOLU : résolu || F <= U2 : meilleur mouvement
            Array.Fill(lMeilleursMouvements, INCONNU);
            if (lMeilleursMouvementsAvant != null)
            {
                for (int i = 0; i < lMeilleursMouvementsAvant.Length; i++)
                {
                    lMeilleursMouvements[i] = lMeilleursMouvementsAvant[i];
                }
            }

            int nbCouches = (etape == etapeOrientation ? 2 : 1);
            uint Index(int[] cube) => (etape == etapeOrientation ? IndexEtatOrientation222(cube) : IndexEtatSolve222(cube));

            lMeilleursMouvements[Index(cube0)] = RESOLU;

            Queue<int[]> fileProfondeurActu = new(), fileProchaineProfondeur = new();
            fileProfondeurActu.Enqueue(cube0);
            int[] lMouvementsAutorisesBFS = (etape == etapeOrientation ? new int[] { X, X_, X2, Y, Y_, Y2, Z, Z_, Z2 } : new int[] { R, R_, R2, F, F_, F2, U, U_, U2 });
            List<(float temps, uint nbEtats)> lTempsProfondeur = new() { (0, 1) };
            uint nbEtatsVisites = 1;
            int profondeurMax = 0;
            float tempsDebut = Time.realtimeSinceStartup;
            while (fileProfondeurActu.Count > 0)
            {
                int[] cube = fileProfondeurActu.Dequeue();
                foreach (int lettre in lMouvementsAutorisesBFS)
                {
                    int[] cube2 = MouvementCubeEssai(cube, nbCouches, 0, lettre, 2);
                    uint index = Index(cube2);
                    if (lMeilleursMouvements[index] == INCONNU)
                    {
                        lMeilleursMouvements[index] = lMouvements[lettre].mouvementOppose;
                        fileProchaineProfondeur.Enqueue(cube2);
                        nbEtatsVisites++;
                        if (nbEtatsVisites % 50000 == 0)
                        {
                            string[] lLignes = new string[profondeurMax + 2];
                            for (int p = 0; p <= profondeurMax; p++)
                            {
                                lLignes[p] = $"profondeur {p} : {lTempsProfondeur[p].nbEtats} états visités | {AffichageTemps(1_000_000 * lTempsProfondeur[p].temps)}";
                            }
                            lLignes[^1] = $"==> {nbEtatsVisites} états visités | {AffichageTemps(1_000_000 * (Time.realtimeSinceStartup - tempsDebut))}";
                            System.IO.File.WriteAllLines(cheminProgression222, lLignes);
                        }
                    }
                }
                if (fileProfondeurActu.Count == 0)
                {
                    profondeurMax++;
                    (fileProfondeurActu, fileProchaineProfondeur) = (fileProchaineProfondeur, fileProfondeurActu);
                    lTempsProfondeur.Add((Time.realtimeSinceStartup - tempsDebut, nbEtatsVisites));
                    string[] lLignes = new string[profondeurMax + 2];
                    for (int p = 0; p <= profondeurMax; p++)
                    {
                        lLignes[p] = $"profondeur {p} : {lTempsProfondeur[p].nbEtats} états visités | {AffichageTemps(1_000_000 * lTempsProfondeur[p].temps)}";
                    }
                    System.IO.File.WriteAllLines(cheminProgression222, lLignes);
                }
            }

            if (ecriture)
            {
                using (BinaryWriter writer = new(File.Open(cheminTable222, FileMode.Create)))
                {
                    writer.Write(lMeilleursMouvements.Length);
                    foreach (int mouvement in lMeilleursMouvements)
                    {
                        writer.Write(mouvement);
                    }
                }
            }

            return lMeilleursMouvements;
        }

        if (File.Exists(cheminTable222))
        {
            using (BinaryReader reader = new(File.OpenRead(cheminTable222)))
            {
                if (reader.ReadInt32() == 3_674_160 + 24)
                    return;
            }
        }

        int dimensionCubeAvant = dimensionCube;
        dimensionCube = 2;
        CreerCube(creationForcee: true);
        int[] cube0 = CubeCubiesToCubeEtat(cubeCubies, 2);

        int[] lMeilleursMouvementsOrientation = BFS(etape: etapeOrientation, cube0: cube0, nbEtatsTheorique: 24, ecriture: false);
        BFS(etape: etapeSolve, cube0: cube0, nbEtatsTheorique: 3_674_160 + 24, ecriture: true, lMeilleursMouvementsAvant: lMeilleursMouvementsOrientation);

        dimensionCube = dimensionCubeAvant;
        CreerCube(creationForcee: true);
    }
}