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
    (List<(int, int, int)>, Dictionary<string, float>) SolveParEtape(int[] cube, int dimension, int nbIterations, List<(int, int, int)> lMouvementsUtiles, Func<int[], int, int> Heuristique, string nomEtape)
    {
        /*
         Mettre ça : 
         foreach (string cle in dicoDtRechercheEtape.Keys)
         {
             dicoDtRecherche[cle] += dicoDtRechercheEtape[cle];
         }
        */
        (List<(int, int, int)>, Dictionary<string, float>) A_Star()
        {
            Dictionary<string, float> dicoDt = new() { { "Heap", 0 }, { "HashSet", 0 }, { "Cle", 0 }, { "Heuristique", 0 }, { "CopieLMouvements", 0 }, { "MouvementEssai", 0 } };
            float tempsDebut;

            List<(int, int[], List<(int, int, int)>)> heap = new();

            tempsDebut = Time.realtimeSinceStartup;
            int h0 = Heuristique(cube, dimension);
            dicoDt["Heuristique"] += Time.realtimeSinceStartup - tempsDebut;

            tempsDebut = Time.realtimeSinceStartup;
            Heappush(heap, (h0, cube, new()));
            dicoDt["Heap"] += Time.realtimeSinceStartup - tempsDebut;

            tempsDebut = Time.realtimeSinceStartup;
            ulong cle0 = CleCubeEssai(cube, dimension);
            dicoDt["Cle"] += Time.realtimeSinceStartup - tempsDebut;

            tempsDebut = Time.realtimeSinceStartup;
            HashSet<ulong> sVus = new();
            sVus.Add(cle0);
            dicoDt["HashSet"] += Time.realtimeSinceStartup - tempsDebut;

            int scoreMin = h0;
            List<(int, int, int)> lMouvementsSolve = new();

            bool resolu = (h0 == 0);
            int iteration;
            for (iteration = 0; (iteration < nbIterations && !resolu && heap.Count > 0); iteration++)
            {
                tempsDebut = Time.realtimeSinceStartup;
                (int _, int[] cubeEssai, List<(int, int, int)> lMouvementsEssai) = Heappop(heap);
                dicoDt["Heap"] += Time.realtimeSinceStartup - tempsDebut;

                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsUtiles)
                {
                    tempsDebut = Time.realtimeSinceStartup;
                    int[] cubeProchainEssai = MouvementCubeEssai(cubeEssai, nbCouches, coucheDepart, lettre, dimension);
                    dicoDt["MouvementEssai"] += Time.realtimeSinceStartup - tempsDebut;

                    tempsDebut = Time.realtimeSinceStartup;
                    ulong cle = CleCubeEssai(cubeProchainEssai, dimension);
                    dicoDt["Cle"] += Time.realtimeSinceStartup - tempsDebut;

                    tempsDebut = Time.realtimeSinceStartup;
                    if (sVus.Contains(cle))
                        continue;
                    sVus.Add(cle);
                    dicoDt["HashSet"] += Time.realtimeSinceStartup - tempsDebut;

                    tempsDebut = Time.realtimeSinceStartup;
                    List<(int, int, int)> lMouvementsProchainEssai = new(lMouvementsEssai) { (nbCouches, coucheDepart, lettre) };
                    dicoDt["CopieLMouvements"] += Time.realtimeSinceStartup - tempsDebut;

                    tempsDebut = Time.realtimeSinceStartup;
                    int g = lMouvementsProchainEssai.Count;
                    int h = Heuristique(cubeProchainEssai, dimension);
                    if (h < scoreMin)
                    {
                        scoreMin = h;
                        lMouvementsSolve = lMouvementsProchainEssai;
                    }
                    if (h == 0)
                    {
                        resolu = true;
                        break;
                    }
                    dicoDt["Heuristique"] += Time.realtimeSinceStartup - tempsDebut;

                    tempsDebut = Time.realtimeSinceStartup;
                    Heappush(heap, (g + h, cubeProchainEssai, lMouvementsProchainEssai));
                    dicoDt["Heap"] += Time.realtimeSinceStartup - tempsDebut;
                }
            }

            if (affichagesIntermediairesSolveur)
                Debug.Log($"Solve par A* du {dimension}x{dimension}x{dimension} de {nomEtape} : resolu {resolu} | scoreMin {scoreMin} | iterations : {iteration} | lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
            return (lMouvementsSolve, dicoDt);
        }

        List<(int, int, int)> IDA_Star()
        {
            int Recherche(int g, int[] cubeEssai, int seuil, Stack<(int, int, int)> pileMouvementsSolveEssai, HashSet<ulong> sVus)
            {
                int h = Heuristique(cubeEssai, dimension);
                int f = g + h;
                if (f > seuil)
                    return f;
                if (h == 0)
                    return RESOLU;

                int seuilMin = int.MaxValue;
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsUtiles)
                {
                    int[] cubeProchainEssai = MouvementCubeEssai(cubeEssai, nbCouches, coucheDepart, lettre, dimension);
                    ulong cleProchainEssai = CleCubeEssai(cubeProchainEssai, dimension);
                    if (sVus.Contains(cleProchainEssai))
                    {
                        continue;
                    }
                    sVus.Add(cleProchainEssai);
                    pileMouvementsSolveEssai.Push((nbCouches, coucheDepart, lettre));
                    int resultatProchainEssai = Recherche(g + 1, cubeProchainEssai, seuil, pileMouvementsSolveEssai, sVus);
                    if (resultatProchainEssai == RESOLU)
                    {
                        return RESOLU;
                    }
                    pileMouvementsSolveEssai.Pop();
                    sVus.Remove(cleProchainEssai);

                    seuilMin = (resultatProchainEssai < seuilMin ? resultatProchainEssai : seuilMin);
                }
                return seuilMin;
            }

            Stack<(int, int, int)> pileMouvementsSolveEssai = new();
            HashSet<ulong> sVus = new();
            ulong cleCubeInitial = CleCubeEssai(cube, dimension);
            int seuil = Heuristique(cube, dimension);
            while (true)
            {
                pileMouvementsSolveEssai.Clear();
                sVus.Clear();
                sVus.Add(cleCubeInitial);
                int resultat = Recherche(0, cube, seuil, pileMouvementsSolveEssai, sVus);
                if (resultat == RESOLU)
                {
                    break;
                }
                seuil = resultat;
            }
            List<(int, int, int)> lMouvementsSolve = pileMouvementsSolveEssai.Reverse().ToList();

            if (affichagesIntermediairesSolveur)
                Debug.Log($"Solve par IDA* du {dimension}x{dimension}x{dimension} de {nomEtape} : seuilFinal {seuil} | lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
            return lMouvementsSolve;
        }

        List<(int, int, int)> lMouvementsSolve = new();
        Dictionary<string, float> dicoDtExploration = new();
        if (modeExploration == ModesExplorations.A_Star)
            (lMouvementsSolve, dicoDtExploration) = A_Star();
        else if (modeExploration == ModesExplorations.IDA_Star)
            lMouvementsSolve = IDA_Star();
        return (lMouvementsSolve, dicoDtExploration);
    }

    List<(int, int, int)> SolveCentres(int[] cube0, int dimension)
    {
        /*Nécessite rien*/
        List<(int, int, int)> lMouvementsSolve = new();
        lMouvementsSolve.Add((-1, -45, Y));

        int[] cube = (int[])cube0.Clone();
        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;

        void FaireCentre(int faceReserve, int[] lFacesRecherche, int couleurCentre)
        {
            for (int xBarre = 1; xBarre < dimension-1; xBarre++)
            {
                FaireBarreCentre(xBarre, faceReserve, lFacesRecherche, couleurCentre);
            }
        }
        
        void FaireBarreCentre(int xBarre, int faceReserve, int[] lFacesRecherche, int couleurCentre)
        {            
            bool barreDejaFaite = true;
            for (int yBarre = 1; yBarre < dimension - 1; yBarre++)
            {
                if (cube[xBarre * ix + yBarre * iy + Front] != couleurCentre)
                    barreDejaFaite = false;
            }
            if (barreDejaFaite)
                return;

            for (int yBarre = 1; yBarre < dimension - 1; yBarre++)
            {
                if (dimension % 2 == 1 && xBarre == dimension / 2 && yBarre == dimension / 2)//voir en dessous
                    continue;
                MettreStickerBarre(xBarre, yBarre, faceReserve, lFacesRecherche, couleurCentre);
            }

            List<(int, int, int)> lMouvementsMettreBarre = new();
            if (xBarre < dimension / 2)
                lMouvementsMettreBarre.AddRange(new List<(int, int, int)> { (1, xBarre, L), (1, 0, F2), (1, xBarre, L_), (1, 0, F2) });
            else if (xBarre == dimension / 2 && dimension % 2 == 1)
                lMouvementsMettreBarre.AddRange(new List<(int, int, int)> { (1, 0, U), (1, xBarre, L_), (1, 0, U_), (1, xBarre, L) });
            else
                lMouvementsMettreBarre.AddRange(new List<(int, int, int)> { (1, 0, F2), (1, xBarre, L), (1, 0, F2), (1, xBarre, L_) });
            lMouvementsSolve.AddRange(lMouvementsMettreBarre);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsMettreBarre)
            {
                cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
            }
        }
        
        void MettreStickerBarre(int xBarre, int yBarre, int faceReserve, int[] lFacesRecherche, int couleurCentre)
        {
            if (cube[xBarre * ix + (dimension - 1) * iy + (dimension - 1 - yBarre) * iz + Up] == couleurCentre)
                return;

            int lettreFaceReserve = -1, lettreInverseFaceReserve = -1, lettreHalfFaceReserve = -1, lettreMettreUp = -1, lettreMettreFaceReserve = -1;
            if (faceReserve == Back)
                (lettreFaceReserve, lettreInverseFaceReserve, lettreHalfFaceReserve, lettreMettreUp, lettreMettreFaceReserve) = (B, B_, B2, R_, R);
            else if (faceReserve == Right)
                (lettreFaceReserve, lettreInverseFaceReserve, lettreHalfFaceReserve, lettreMettreUp, lettreMettreFaceReserve) = (R, R_, R2, F_, F);
            else
                Debug.LogError($"faceReserve {faceReserve} pas encore implémentée !");

            List<(int, int, int)> lMouvementsMettreSurBack = new();
            //Détecter la position d'un cubie valide
            (int, int)[] lPositionsPossibles = new (int, int)[] { (yBarre, xBarre), (xBarre, dimension - 1 - yBarre), (dimension - 1 - yBarre, dimension - 1 - xBarre), (dimension - 1 - xBarre, yBarre) };
            int x = -1, y = -1, z = -1, face = -1;
            foreach (int f in lFacesRecherche)
            {
                Vector3Int positionFace = lFacesPatron[f].positionFace * (dimension - 1);
                Vector3Int direction2Face = lFacesPatron[f].direction2Face;
                Vector3Int direction3Face = lFacesPatron[f].direction3Face;
                bool trouve = false;
                for (int o = 0; o < 4; o++)
                {
                    (int j, int k) = lPositionsPossibles[o];
                    Vector3Int position = positionFace + j * direction2Face + k * direction3Face;
                    if (cube[position.x * ix + position.y * iy + position.z * iz + f] == couleurCentre && (f != Front || position.x >= xBarre) && (f != Up || position.x != xBarre || (dimension - 1 - position.z) > yBarre))
                    {
                        (x, y, z, face) = (position.x, position.y, position.z, f);
                        trouve = true;
                        break;
                    }
                }
                if (trouve)
                    break;
            }
            
            //Mettre le cubie sur faceReserve
            if (face == -1)
                Debug.LogError($"Wtf on a pas trouvé de bon sticker !");
            else
            {
                if (faceReserve == Back)
                {
                    if (face == Up)
                    {
                        if (x == xBarre)
                        {
                            int lettreRetournementFaceReserve = ((dimension % 2 == 1 && z == dimension / 2) ? lettreFaceReserve : lettreHalfFaceReserve);
                            lMouvementsMettreSurBack.AddRange(new List<(int, int, int)> { (1, 0, U_), (1, z, R), (1, 0, lettreRetournementFaceReserve), (1, z, R_), (1, 0, U) });
                        }
                        else
                        {
                            int lettreRetournementFaceReserve = ((dimension % 2 == 1 && x == dimension / 2) ? lettreFaceReserve : lettreHalfFaceReserve);
                            lMouvementsMettreSurBack.AddRange(new List<(int, int, int)> { (1, (dimension - 1 - x), R), (1, 0, lettreRetournementFaceReserve), (1, (dimension - 1 - x), R_) });
                        }
                    }
                    else if (face == Front)
                    {
                        int lettreRetournementFaceReserve = ((dimension % 2 == 1 && x == dimension / 2) ? lettreFaceReserve : lettreHalfFaceReserve);
                        lMouvementsMettreSurBack.AddRange(new List<(int, int, int)> { (1, (dimension - 1 - x), R2), (1, 0, lettreRetournementFaceReserve), (1, (dimension - 1 - x), R2) });
                    }
                    else if (face == Down)
                    {
                        int lettreRetournementFaceReserve = ((dimension % 2 == 1 && x == dimension / 2) ? lettreFaceReserve : lettreHalfFaceReserve);
                        lMouvementsMettreSurBack.AddRange(new List<(int, int, int)> { (1, (dimension - 1 - x), R_), (1, 0, lettreRetournementFaceReserve), (1, (dimension - 1 - x), R) });
                    }
                    else if (face == Right)
                    {
                        int lettreRetournementFaceReserve = ((dimension % 2 == 1 && y == dimension / 2) ? lettreFaceReserve : lettreHalfFaceReserve);
                        lMouvementsMettreSurBack.AddRange(new List<(int, int, int)> { (1, y, D), (1, 0, lettreRetournementFaceReserve), (1, y, D_) });
                    }
                    else if (face == Left)
                    {
                        int lettreRetournementFaceReserve = ((dimension % 2 == 1 && y == dimension / 2) ? lettreFaceReserve : lettreHalfFaceReserve) ;
                        lMouvementsMettreSurBack.AddRange(new List<(int, int, int)> { (1, y, D_), (1, 0, lettreRetournementFaceReserve), (1, y, D) });
                    }
                }
                else if (faceReserve == Right)
                {
                    if (face == Up)
                    {
                        if (dimension-1-z < yBarre)
                        {
                            int lettreRetournementFaceReserve = ((dimension % 2 == 1 && x == dimension / 2) ? lettreFaceReserve : lettreHalfFaceReserve);
                            lMouvementsMettreSurBack.AddRange(new List<(int, int, int)> { (1, 0, U_), (1, x, F), (1, 0, lettreRetournementFaceReserve), (1, x, F_), (1, 0, U) });
                        }
                        else
                        {
                            int lettreRetournementFaceReserve = ((dimension % 2 == 1 && z == dimension / 2) ? lettreFaceReserve : lettreHalfFaceReserve);
                            lMouvementsMettreSurBack.AddRange(new List<(int, int, int)> { (1, z, F), (1, 0, lettreRetournementFaceReserve), (1, z, F_) });
                        }
                    }
                    else if (face == Front)
                    {
                        int lettreRetournementFaceReserve = ((dimension % 2 == 1 && x == dimension / 2) ? lettreFaceReserve : lettreHalfFaceReserve);
                        lMouvementsMettreSurBack.AddRange(new List<(int, int, int)> { (1, 0, F), (1, (dimension - 1 - x), D), (1, 0, lettreRetournementFaceReserve), (1, (dimension - 1 - x), D_), (1, 0, F_) });
                    }
                    else if (face == Back)
                    {
                        int lettreRetournementFaceReserve = ((dimension % 2 == 1 && y == dimension / 2) ? lettreFaceReserve : lettreHalfFaceReserve);
                        lMouvementsMettreSurBack.AddRange(new List<(int, int, int)> { (1, y, D_), (1, 0, lettreRetournementFaceReserve), (1, y, D) });
                    }
                    else if (face == Down)
                    {
                        int lettreRetournementFaceReserve = ((dimension % 2 == 1 && z == dimension / 2) ? lettreFaceReserve : lettreHalfFaceReserve);
                        lMouvementsMettreSurBack.AddRange(new List<(int, int, int)> { (1, z, F_), (1, 0, lettreRetournementFaceReserve), (1, z, F) });
                    }
                    else if (face == Left)
                    {
                        int lettreRetournementFaceReserve = ((dimension % 2 == 1 && z == dimension / 2) ? lettreFaceReserve : lettreHalfFaceReserve);
                        lMouvementsMettreSurBack.AddRange(new List<(int, int, int)> { (1, z, F2), (1, 0, lettreRetournementFaceReserve), (1, z, F2) });
                    }
                }
                else if (face != Up)
                    Debug.LogError($"faceReserve {faceReserve} pas encore implémentée !");
            }

            lMouvementsSolve.AddRange(lMouvementsMettreSurBack);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsMettreSurBack)
            {
                cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
            }

            //Mettre le cubie au dessus de où il doit être sur Up
            List<(int, int, int)> lMouvementsMettreDansBarre = new();
            Vector3Int positionFaceReserve = new(), direction2FaceReserve = new(), direction3FaceReserve = new();
            if (faceReserve == Back)
            {
                positionFaceReserve = new(0, 0, dimension - 1);
                direction2FaceReserve = new(0, 1, 0);
                direction3FaceReserve = new(1, 0, 0);
            }
            else if (faceReserve == Right)
            {
                positionFaceReserve = new(dimension-1, dimension-1, dimension-1);
                direction2FaceReserve = new(0, 0, -1);
                direction3FaceReserve = new(0, -1, 0);
            }
            else
                Debug.LogError($"faceReserve {faceReserve} pas encore implémentée !");

            int orientationCubie = -1;
            for (int o = 0; o < 4; o++)
            {
                (int j, int k) = lPositionsPossibles[o];
                Vector3Int position = positionFaceReserve + j * direction2FaceReserve + k * direction3FaceReserve;
                if (cube[position.x * ix + position.y * iy + position.z * iz + faceReserve] == couleurCentre)
                    orientationCubie = o;
            }
            if (orientationCubie == 1)
                lMouvementsMettreDansBarre.Add((1, 0, lettreInverseFaceReserve));
            else if (orientationCubie == 2)
                lMouvementsMettreDansBarre.Add((1, 0, lettreHalfFaceReserve));
            else if (orientationCubie == 3)
                lMouvementsMettreDansBarre.Add((1, 0, lettreFaceReserve));
            else if (orientationCubie != 0)
                Debug.LogError($"Wtf on ne trouve pas le cubie sur faceReserve ({faceReserve}) ! (couleurCentre {couleurCentre} orientationCubie = {orientationCubie} (x, y, z, faceAvant) = {(x, y, z, face)} (xB, yB) {(xBarre, yBarre)})");

            //Mettre le cubie sur la barre
            if (faceReserve == Back)
            {
                if (xBarre < dimension / 2)
                {
                    if (yBarre < dimension / 2)
                        lMouvementsMettreDansBarre.AddRange(new List<(int, int, int)> { (1, 0, B_), (1, 0, U_), (1, yBarre, L), (1, 0, U_), (1, yBarre, L_), (1, 0, U2) });
                    else
                        lMouvementsMettreDansBarre.AddRange(new List<(int, int, int)> { (1, 0, B_), (1, 0, U_), (1, yBarre, L), (1, 0, U), (1, yBarre, L_) });
                }
                else
                {
                    if (yBarre < dimension / 2)
                        lMouvementsMettreDansBarre.AddRange(new List<(int, int, int)> { (1, 0, B), (1, 0, U), (1, yBarre, R_), (1, 0, U), (1, yBarre, R), (1, 0, U2) });
                    else
                        lMouvementsMettreDansBarre.AddRange(new List<(int, int, int)> { (1, 0, B), (1, 0, U), (1, yBarre, R_), (1, 0, U_), (1, yBarre, R) });
                }
            }
            else if (faceReserve == Right)
            {
                if (xBarre < dimension / 2)
                {
                    if (yBarre < dimension / 2)
                        lMouvementsMettreDansBarre.AddRange(new List<(int, int, int)> { (1, dimension - 1 - yBarre, F_), (1, 0, U_), (1, dimension - 1 - yBarre, F), (1, 0, U) });
                    else
                        lMouvementsMettreDansBarre.AddRange(new List<(int, int, int)> { (1, dimension - 1 - yBarre, F_), (1, 0, U), (1, dimension - 1 - yBarre, F), (1, 0, U_) });
                }
                else
                {
                    if (yBarre < dimension / 2)
                        lMouvementsMettreDansBarre.AddRange(new List<(int, int, int)> { (1, dimension - 1 - yBarre, F_), (1, 0, U), (1, dimension - 1 - yBarre, F), (1, 0, U_) });
                    else
                        lMouvementsMettreDansBarre.AddRange(new List<(int, int, int)> { (1, dimension - 1 - yBarre, F_), (1, 0, U_), (1, dimension - 1 - yBarre, F), (1, 0, U) });
                }
            }
            else
                Debug.LogError($"faceReserve {faceReserve} pas encore implémentée !");


            lMouvementsSolve.AddRange(lMouvementsMettreDansBarre);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsMettreDansBarre)
            {
                cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
            }
        }

        //Mettre le centre blanc sur Front si centre fixe
        if (dimension%2 == 1)
        {
            (int nbCouches, int coucheDepart, int lettre) rotation = new();
            if (cube[dimension/2*iy + dimension/2*iz + Left] == CouleurDown)
                rotation = (dimension, 0, Y_);
            else if (cube[(dimension-1)*ix + dimension/2*iy + dimension/2*iz + Right] == CouleurDown)
                rotation = (dimension, 0, Y);
            else if (cube[dimension/2*ix + (dimension-1)*iy + dimension/2*iz + Up] == CouleurDown)
                rotation = (dimension, 0, X_);
            else if (cube[dimension / 2 * ix + dimension / 2 * iz + Down] == CouleurDown)
                rotation = (dimension, 0, X);
            else if (cube[dimension/2*ix + dimension/2*iy + (dimension-1)*iz + Back] == CouleurDown)
                rotation = (dimension, 0, X2);
            else if (cube[dimension / 2 * ix + dimension / 2 * iy + Front] != CouleurDown)
                Debug.LogError($"Pas de centre blanc trouvé !");
            lMouvementsSolve.Add(rotation);
            cube = MouvementCubeEssai(cube, rotation.nbCouches, rotation.coucheDepart, rotation.lettre, dimension);
        }

        //Centre Blanc
        FaireCentre(Back, new int[] {Front, Back, Right, Left, Up, Down}, CouleurDown);

        lMouvementsSolve.Add((dimension, 0, X2));
        cube = MouvementCubeEssai(cube, dimension, 0, X2, dimension);

        //Centre Jaune
        FaireCentre(Right, new int[] {Front, Right, Left, Up, Down}, CouleurUp);

        lMouvementsSolve.Add((dimension, 0, Y));
        cube = MouvementCubeEssai(cube, dimension, 0, Y, dimension);

        //Centre Latéral 1
        int couleurLateral1 = cube[dimension / 2 * ix + dimension / 2 * iy + Front];
        int couleurLateral2 = -1, couleurLateral3 = -1;
        if (couleurLateral1 == CouleurFront)
            (couleurLateral2, couleurLateral3) = (CouleurRight, CouleurBack);
        else if (couleurLateral1 == CouleurRight)
            (couleurLateral2, couleurLateral3) = (CouleurBack, CouleurLeft);
        else if (couleurLateral1 == CouleurBack)
            (couleurLateral2, couleurLateral3) = (CouleurLeft, CouleurFront);
        else if (couleurLateral1 == CouleurLeft)
            (couleurLateral2, couleurLateral3) = (CouleurFront, CouleurRight);
        else
            Debug.Log($"Wtf la couleurLateral1 {couleurLateral1} n'est pas conforme !");

        FaireCentre(Back, new int[] { Front, Back, Up, Down }, couleurLateral1);

        lMouvementsSolve.Add((dimension, 0, X_));
        cube = MouvementCubeEssai(cube, dimension, 0, X_, dimension);

        //Centre Latéral 2
        FaireCentre(Back, new int[] { Front, Back, Up }, couleurLateral2);

        lMouvementsSolve.Add((dimension, 0, X_));
        cube = MouvementCubeEssai(cube, dimension, 0, X_, dimension);

        //Centre Latéral 2
        //FaireCentre(Up, new int[] { Up }, couleurLateral3);
        for (int yBarre=1; yBarre<dimension-1; yBarre++)
        {
            for (int xBarre=1; xBarre<dimension-1; xBarre++)
            {
                if (cube[xBarre * ix + (dimension - 1 - yBarre) * iy + Front] == couleurLateral3)
                    continue;
                int index = xBarre * ix + (dimension-1)*iy + (dimension - 1 - yBarre) * iz + Up;
                for (int _ = 0; _ < 4; _++)
                {
                    
                    if (cube[index] == couleurLateral3)
                        break;
                    cube = MouvementCubeEssai(cube, 1, 0, U, dimension);
                    lMouvementsSolve.Add((1, 0, U));
                }
                if (cube[index] == couleurLateral3)
                {
                    List<(int, int, int)> lMouvementsEchange = new();
                    if (xBarre < dimension / 2)
                    {
                        if (yBarre < dimension / 2)
                            lMouvementsEchange.AddRange(new List<(int, int, int)> { (1, xBarre, L), (1, 0, F), (1, dimension - 1 - yBarre, L), (1, 0, F_), (1, xBarre, L_), (1, 0, F), (1, dimension - 1 - yBarre, L_), (1, 0, F_) });
                        else
                            lMouvementsEchange.AddRange(new List<(int, int, int)> { (1, xBarre, L), (1, 0, F_), (1, yBarre, L), (1, 0, F), (1, xBarre, L_), (1, 0, F_), (1, yBarre, L_), (1, 0, F) });
                    }
                    else
                    {
                        if (yBarre < dimension / 2)
                            lMouvementsEchange.AddRange(new List<(int, int, int)> { (1, xBarre, L), (1, 0, F_), (1, yBarre, L), (1, 0, F), (1, xBarre, L_), (1, 0, F_), (1, yBarre, L_), (1, 0, F) });
                        else
                            lMouvementsEchange.AddRange(new List<(int, int, int)> { (1, xBarre, L), (1, 0, F), (1, dimension - 1 - yBarre, L), (1, 0, F_), (1, xBarre, L_), (1, 0, F), (1, dimension - 1 - yBarre, L_), (1, 0, F_) });
                    }
                    lMouvementsSolve.AddRange(lMouvementsEchange);
                    foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEchange)
                    {
                        cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
                    }
                }
                else
                    Debug.LogError($"Wtf après les rotations on n'atteint même pas la bonne couleur {couleurLateral3}");
            }
        }
        lMouvementsSolve.Add((-1, 0, Y));

        if (affichagesIntermediairesSolveur)
            Debug.Log($"Solve par algorithmes du {dimension}x{dimension}x{dimension} des centres en {lMouvementsSolve.Count} mouvements : lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
        return lMouvementsSolve;
    }

    List<(int, int, int)> SolveOrientationCentreBlanc(int[] cube, int dimension)
    {
        /*Nécessite que les centres soient faits*/
        List<(int, int, int)> lMouvementsSolve = new();

        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;

        int faceCentre = -1;
        for (int f=0; f<6; f++)
        {
            Vector3Int positionFace = lFacesPatron[f].positionFace * (dimension - 1);
            Vector3Int direction2Face = lFacesPatron[f].direction2Face;
            Vector3Int direction3Face = lFacesPatron[f].direction3Face;
            Vector3Int position = positionFace + (dimension / 2) * direction2Face + (dimension / 2) * direction3Face;
            if (cube[position.x * ix + position.y * iy + position.z * iz + f] == CouleurDown)
                faceCentre = f;
        }
        if (faceCentre == Front)
            lMouvementsSolve.Add((dimension, 0, X_));
        else if (faceCentre == Back)
            lMouvementsSolve.Add((dimension, 0, X));
        else if (faceCentre == Right)
            lMouvementsSolve.Add((dimension, 0, Z));
        else if (faceCentre == Left)
            lMouvementsSolve.Add((dimension, 0, Z_));
        else if (faceCentre == Up)
            lMouvementsSolve.Add((dimension, 0, X2));
        else if (faceCentre != Down)
            Debug.LogError($"Wtf il n'y a pas de centres blanc");
        
        if (affichagesIntermediairesSolveur)
            Debug.Log($"Solve par algorithmes du {dimension}x{dimension}x{dimension} de l'orientation du centre blanc (en bas) en {lMouvementsSolve.Count} mouvements : lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
        return lMouvementsSolve;
    }

    List<(int, int, int)> SolveAretes(int[] cube, int dimension)
    {
        /*Nécessite que les centres soient faits et le centre blanc en bas*/
        List<(int, int, int)> lMouvementsSolve = new();
        lMouvementsSolve.Add((-1, -90, Y));

        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;

        (Vector3Int positionArete, Vector3Int directionArete, int face1, int face2)[] lAretes = 
        { 
            //Faces Latérales
            (new(0, dimension - 1, 0),                     new(0, -1, 0), Front, Left),
            (new(dimension-1, dimension - 1, 0),           new(0, -1, 0), Right, Front),
            (new(dimension-1, dimension - 1, dimension-1), new(0, -1, 0), Back,  Right),
            (new(0, dimension - 1, dimension-1),           new(0, -1, 0), Left,  Back),
            //Up
            (new(0, dimension - 1, dimension-1),           new(0, 0, -1), Up,    Left),
            (new(0, dimension - 1, 0),                     new(1, 0, 0),  Up,    Front),
            (new(dimension-1, dimension - 1, 0),           new(0, 0, 1),  Up,    Right),
            (new(dimension-1, dimension - 1, dimension-1), new(-1, 0, 0), Up,    Back),
            //Down
            (new(0, 0, 0),                                 new(0, 0, 1),  Down,  Left),
            (new(dimension-1, 0, 0),                       new(-1, 0, 0), Down,  Front),
            (new(dimension - 1, 0, dimension-1),           new(0, 0, -1), Down,  Right),
            (new(0, 0, dimension-1),                       new(1, 0, 0),  Down,  Back)
        };

        for (int arete=0; arete<11; arete++)
        {
            int couleur1 = cube[(dimension - 2) * iy + Front], couleur2 = cube[(dimension - 2) * iy + Left];
            for (int yArete=1; yArete<dimension-1; yArete++)
            {
                if (cube[(dimension - 1 - yArete) * iy + Front] == couleur1 && cube[(dimension - 1 - yArete) * iy + Left] == couleur2)
                    continue;

                int xAreteAMettre = -1, yAreteAMettre = -1, zAreteAMettre = -1, iAreteAMettre = -1;
                for (int iA=0; iA<lAretes.Length; iA++)
                {
                    (Vector3Int positionArete, Vector3Int directionArete, int face1, int face2) = lAretes[iA];

                    Vector3Int position = positionArete + yArete * directionArete;
                    int index = position.x * ix + position.y * iy + position.z * iz;
                    int c1 = cube[index + face1], c2 = cube[index + face2];
                    if (c1 == couleur1 && c2 == couleur2)
                        (xAreteAMettre, yAreteAMettre, zAreteAMettre, iAreteAMettre) = (position.x, position.y, position.z, iA);

                    Vector3Int position2 = positionArete + (dimension-1-yArete) * directionArete;
                    int index2 = position2.x * ix + position2.y * iy + position2.z * iz;
                    int c3 = cube[index2 + face2], c4 = cube[index2 + face1];
                    if (c3 == couleur1 && c4 == couleur2)
                        (xAreteAMettre, yAreteAMettre, zAreteAMettre, iAreteAMettre) = (position2.x, position2.y, position2.z, iA);

                }

                List<(int, int, int)> lMouvementsMettreUpFrontOuFrontRight = new();
                if (iAreteAMettre == -1)
                    Debug.LogError($"Wtf on n'a pas trouvé d'aretes qui convenait ! (x, y, z, iA) {(xAreteAMettre, yAreteAMettre, zAreteAMettre, iAreteAMettre)} (c1, c2) {(couleur1, couleur2)}");
                //Sur les Faces Latérales
                else if (iAreteAMettre == 0)
                {
                    if (arete < 7)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, yAreteAMettre, D), (1, 0, F_), (1, 0, U), (1, 0, F), (1, 0, U_) };
                    else if (arete < 8)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, yAreteAMettre, D), (1, 0, R), (1, 0, U_), (1, 0, R_), (1, 0, U2) };
                    else
                    {
                        if (dimension%2 == 1 && yAreteAMettre == dimension/2)
                            lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (yArete - 1, 1, D_), (1, 0, L_), (1, 0, U_), (1, 0, L), (1, 0, U), (1, 0, F), (1, 0, U_), (1, 0, F_), (yArete-1, 1, D), (1, 0, F2) };
                        else 
                            lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, yAreteAMettre, U), (1, 0, L_), (1, 0, U_), (1, 0, L), (1, 0, U), (1, 0, F), (1, 0, U_), (1, 0, F_), (1, yAreteAMettre, U_), (1, 0, L_), (1, 0, U_), (1, 0, L), (1, 0, U), (1, 0, F), (1, 0, U_), (1, 0, F_) };
                    }
                }
                else if (iAreteAMettre == 1)
                {
                    if (arete < 7)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, F_), (1, 0, U), (1, 0, F), (1, 0, U_) };
                    else if (arete < 8)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, R), (1, 0, U_), (1, 0, R_), (1, 0, U2) };
                    else
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { };
                }
                else if (iAreteAMettre == 2)
                {
                    if (arete < 7)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, U_), (1, 0, R_), (1, 0, U), (1, 0, R) };
                    else if (arete == 7)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, U_), (1, 0, B), (1, 0, U_), (1, 0, B_), (1, 0, U_) };
                    else if (arete < 10)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, R2) };
                    else
                        Debug.LogError($"Wtf on trouve l'arete sur {iAreteAMettre} alors que arete = {arete}");
                }
                else if (iAreteAMettre == 3)
                {
                    if (arete < 7)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, U), (1, 0, L), (1, 0, U), (1, 0, L_), (1, 0, U2) };
                    else if (arete == 7)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, L), (1, 0, U), (1, 0, L_), (1, 0, U2) };
                    else if (arete == 8)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, L2), (1, 0, F2), (1, 0, L2) };
                    else
                        Debug.LogError($"Wtf on trouve l'arete sur {iAreteAMettre} alors que arete = {arete}");
                }

                //Sur Up
                else if (iAreteAMettre == 4)
                    lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, U_) };
                else if (iAreteAMettre == 5)
                    lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { };
                else if (iAreteAMettre == 6)
                {
                    if (arete < 5)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, U) };
                    else if (arete == 5)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, U), (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U), (1, 0, R), (1, 0, U2), (1, 0, R_) };
                    else if (arete == 6)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, U), (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U), (1, 0, R), (1, 0, U2), (1, 0, R_) };
                    else
                        Debug.LogError($"Wtf l'arete a mettre n'a pas une position valide : arete {arete} iAreteAMettre {iAreteAMettre} (x, y, z) {(xAreteAMettre, yAreteAMettre, zAreteAMettre)}");
                }
                else if (iAreteAMettre == 7)
                {
                    if (arete < 5)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, U2) };
                    else if (arete == 5)
                        lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, U2), (1, 0, R), (1, 0, U2), (1, 0, R_), (1, 0, U_), (1, 0, R), (1, 0, U_), (1, 0, R_) };
                    else
                        Debug.LogError($"Wtf l'arete a mettre n'a pas une position valide : arete {arete} iAreteAMettre {iAreteAMettre} (x, y, z) {(xAreteAMettre, yAreteAMettre, zAreteAMettre)}");
                }
                //Sur Down
                else if (iAreteAMettre == 8)
                    lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, L2), (1, 0, U_), (1, 0, L2) };
                else if (iAreteAMettre == 9)
                    lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, F2), (1, 0, U), (1, 0, F2), (1, 0, U_) };
                else if (iAreteAMettre == 10)
                    lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, R2), (1, 0, U), (1, 0, R2) };
                else if (iAreteAMettre == 11)
                    lMouvementsMettreUpFrontOuFrontRight = new List<(int, int, int)> { (1, 0, B2), (1, 0, U2), (1, 0, B2) };

                lMouvementsSolve.AddRange(lMouvementsMettreUpFrontOuFrontRight);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsMettreUpFrontOuFrontRight)
                {
                    cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
                }

                List<(int, int, int)> lMouvementsMettreEnPlace = new();
                if (arete < 8)
                {
                    if (cube[yArete * ix + (dimension - 1) * iy + Front] == couleur2 && cube[yArete * ix + (dimension - 1) * iy + Up] == couleur1)
                    {
                        if (arete < 7)
                            lMouvementsMettreEnPlace = new List<(int, int, int)> { (1, 0, F), (1, 0, R_), (1, 0, F_), (1, 0, R), (1, yArete, U) };
                        else if (arete == 7)
                            lMouvementsMettreEnPlace = new List<(int, int, int)> { (1, 0, U_), (1, 0, F_), (1, 0, U), (1, 0, F), (1, 0, U_), (1, yArete, U) };
                        else
                            Debug.LogError($"Wtf l'arete {arete} est impossible à placer! ");
                    }
                    else if (cube[(dimension - 1 - yArete) * ix + (dimension - 1) * iy + Front] == couleur1 && cube[(dimension - 1 - yArete) * ix + (dimension - 1) * iy + Up] == couleur2)
                    {
                        if (arete <= 4)
                            lMouvementsMettreEnPlace = new List<(int, int, int)> { (1, 0, R), (1, 0, U_), (1, 0, R_), (1, yArete, U) };
                        else if (arete == 5 || arete == 6)
                            lMouvementsMettreEnPlace = new List<(int, int, int)> { (1, 0, R), (1, 0, U_), (1, 0, R_), (1, 0, U), (1, yArete, U) };
                        else if (arete == 7)
                            lMouvementsMettreEnPlace = new List<(int, int, int)> { (1, 0, R), (1, 0, U_), (1, 0, R_), (1, 0, U2), (1, yArete, U) };
                        else
                            Debug.LogError($"Wtf l'arete {arete} est impossible à placer! ");
                    }
                    else
                        Debug.LogError($"Wtf l'arete a été mise Up-Front, mais on ne la trouve pas ! (iAreteAMettre {iAreteAMettre})");
                }
                else
                {
                    if (dimension%2 == 1 && yArete == dimension / 2) //cas spécial pour l'arete centrale
                    {
                        if (cube[(dimension - 1) * ix + dimension / 2 * iy + Front] == couleur1)
                            lMouvementsMettreEnPlace = new List<(int, int, int)> { (yArete-1, 1, D_), (1, 0, L_), (1, 0, U_), (1, 0, L), (1, 0, U), (1, 0, F), (1, 0, U_), (1, 0, F_), (yArete - 1, 1, D), (1, 0, F2) };
                        else
                            lMouvementsMettreEnPlace = new List<(int, int, int)> { (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U_), (1, 0, F_), (1, 0, U), (1, 0, F), (yArete - 1, 1, D_), (1, 0, L_), (1, 0, U_), (1, 0, L), (1, 0, U), (1, 0, F), (1, 0, U_), (1, 0, F_), (yArete - 1, 1, D), (1, 0, F2) };
                    }
                    else
                    {
                        if (cube[(dimension - 1) * ix + (dimension - 1 - yArete) * iy + Front] == couleur2 && cube[(dimension - 1) * ix + (dimension - 1 - yArete) * iy + Right] == couleur1)
                            lMouvementsMettreEnPlace = new List<(int, int, int)> { (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U_), (1, 0, F_), (1, 0, U), (1, 0, F), (1, yArete, U_), (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U_), (1, 0, F_), (1, 0, U), (1, 0, F), (1, yArete, U) };
                        else if (cube[(dimension - 1) * ix + yArete * iy + Front] == couleur1 && cube[(dimension - 1) * ix + yArete * iy + Right] == couleur2)
                            lMouvementsMettreEnPlace = new List<(int, int, int)> { (1, yArete, U_), (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U_), (1, 0, F_), (1, 0, U), (1, 0, F), (1, yArete, U) };
                        else
                            Debug.LogError($"Wtf l'arete a été mise Front-Right, mais on ne la trouve pas ! (arete {arete} yArete {yArete} iAreteAMettre {iAreteAMettre})");
                    }
                }

                lMouvementsSolve.AddRange(lMouvementsMettreEnPlace);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsMettreEnPlace)
                {
                    cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
                }
            }

            List<(int, int, int)> lMouvementsRangerArete = new();
            if (arete < 4) //Mettre sur Down
            {
                if (arete < 3)
                    lMouvementsRangerArete = new List<(int, int, int)> { (1, 0, F_), (1, 0, D), (1, 0, F) };
                else
                    lMouvementsRangerArete = new List<(int, int, int)> { (1, 0, L), (1, 0, D_), (1, 0, L_) };
            }
            else if (arete < 8) //Mettre sur Up
                if (arete == 4)
                    lMouvementsRangerArete = new List<(int, int, int)> { (1, 0, L_), (1, 0, U), (1, 0, L), (1, 0, U_) };
                else 
                    lMouvementsRangerArete = new List<(int, int, int)> { (1, 0, L_), (1, 0, U), (1, 0, L) };
            else //Mettre sur Latérales
            {
                lMouvementsRangerArete = new List<(int, int, int)> { (1, 0, B2), (1, 0, L2) };
            }
            lMouvementsSolve.AddRange(lMouvementsRangerArete);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsRangerArete)
            {
                cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
            }

            if (arete == 7) //Réaligner les barres des centres
            {
                int couleurBarre = cube[dimension / 2 * ix + (dimension - 2) * iy + Front];
                for (int y = 2; y < dimension - 1; y++)
                {
                    int gardeFou = 0;
                    while (cube[dimension / 2 * ix + (dimension - 1 - y) * iy + Front] != couleurBarre)
                    {
                        cube = MouvementCubeEssai(cube, 1, y, U, dimension);
                        lMouvementsSolve.Add((1, y, U));
                        if (++gardeFou > 4)
                        {
                            Debug.LogError($"Wtf les centres ne se refont pas bien ! (gardeFou = {gardeFou} couleurBarre {couleurBarre}");
                            break;
                        }
                    }
                }
            }
        }
        
        //Corriger la parité de l'arete
        cube = MouvementCubeEssai(cube, dimension, 0, Z_, dimension);
        lMouvementsSolve.Add((dimension, 0, Z_));
        for (int xArete=1; xArete < dimension/2; xArete++)
        {
            if (cube[xArete * ix + (dimension - 1) * iy + Front] == cube[(xArete + 1) * ix + (dimension - 1) * iy + Front] && cube[xArete * ix + (dimension - 1) * iy + Up] == cube[(xArete + 1) * ix + (dimension - 1) * iy + Up])
                continue;
            List<(int, int, int)> lMouvementsParite = new() { (xArete, 1, R), (1, 0, U2), (dimension, 0, X), (xArete, 1, R), (1, 0, U2), (xArete, 1, R), (1, 0, U2), ((dimension-2-xArete), 1, R_), (1, 0, U2), (xArete, 1, L), (1, 0, U2), (xArete, 1, R_), (1, 0, U2), (xArete, 1, R), (1, 0, U2), (xArete, 1, R_), (1, 0, U2), (xArete, 1, R_) };
            lMouvementsSolve.AddRange(lMouvementsParite);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsParite)
            {
                cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
            }
        }
        cube = MouvementCubeEssai(cube, dimension, 0, Z, dimension);
        lMouvementsSolve.Add((dimension, 0, Z));

        lMouvementsSolve.Add((-1, 0, Y));

        if (affichagesIntermediairesSolveur)
            Debug.Log($"Solve par algorithmes du {dimension}x{dimension}x{dimension} de l'orientation du centre blanc (en bas) en {lMouvementsSolve.Count} mouvements : lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
        return lMouvementsSolve;
    }

    List<(int, int, int)> SolveCroixBlanche(int[] cube0, int dimension)
    {
        /*Nécessite que le centre blanc soit en bas*/
        List<(int, int, int)> lMouvementsSolve = new();

        int[] cube = (int[])cube0.Clone();

        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;

        for (int i = 0; i < 4; i++)
        {
            HashSet<int> sCouleursArete = new();
            sCouleursArete.Add(cube[dimension / 2 * ix + dimension / 2 * iy + 0 * iz + Front]);
            sCouleursArete.Add(cube[dimension/2 * ix + dimension / 2 * iz + Down]);
            foreach ((int x, int y, int z) in new (int, int, int)[] { (0, 0, dimension / 2), (dimension / 2, 0, 0), (dimension - 1, 0, dimension / 2), (dimension / 2, 0, dimension - 1), 
                                                                      (0, dimension / 2, 0), (dimension - 1, dimension / 2, 0), (dimension - 1, dimension / 2, dimension - 1), (0, dimension / 2, dimension - 1), 
                                                                      (0, dimension - 1, dimension / 2), (dimension / 2, dimension - 1, 0), (dimension - 1, dimension - 1, dimension / 2), (dimension / 2, dimension - 1, dimension - 1) })
            {
                int iCouleur = 0;
                bool bonneArete = true;
                int index = x * ix + y * iy + z * iz;
                for (int f = 0; f < 6; f++)
                {
                    if (cube[index + f] == -1)
                        continue;
                    if (!sCouleursArete.Contains(cube[index + f]))
                    {
                        bonneArete = false;
                        break;
                    }
                    iCouleur++;
                }
                if (iCouleur != 2 && bonneArete)
                    Debug.LogAssertion($"Petite erreur....une arete n'a pas 2 stickers...elle en a {iCouleur} à (x, y, z) {(x, y, z)}");
                if (!bonneArete)
                    continue;

                if (x == dimension/2 && y == 0 && z == 0 && cube[x * ix + y * iy + z * iz + Front] == cube[(dimension / 2) * ix + (dimension / 2) * iy + Front])
                    break;

                List<(int, int, int)> lMouvementsMettreEnHautDevant = new();
                if (y == 0)
                {
                    if (x == dimension/2 && z == 0)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, F2) };
                    else if (x == dimension-1 && z == dimension/2)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, R2), (1, 0, U) };
                    else if (x == dimension / 2 && z == dimension-1)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, B2), (1, 0, U2) };
                    else
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, L2), (1, 0, U_) };
                }
                else if (y == dimension / 2)
                {
                    if (x == 0 && z == 0)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, F) };
                    else if (x == 0 && z == dimension - 1)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, L), (1, 0, U_), (1, 0, L_)};
                    else if (x == dimension - 1 && z == 0)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, F_) };
                    else
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, R_), (1, 0, U), (1, 0, R) };
                }
                else
                {
                    if (x == dimension / 2 && z == 0)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { };
                    else if (x == dimension - 1 && z == dimension / 2)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, U) };
                    else if (x == dimension / 2 && z == dimension - 1)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, U2) };
                    else
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, U_) };
                }
                lMouvementsSolve.AddRange(lMouvementsMettreEnHautDevant);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsMettreEnHautDevant)
                {
                    cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
                }

                List<(int, int, int)> lMouvementsMettreEnPlace = new();
                if (cube[(dimension / 2) * ix + (dimension - 1) * iy + Front] == cube[(dimension / 2) * ix + (dimension / 2) * iy + Front])
                    lMouvementsMettreEnPlace = new List<(int, int, int)> { (1, 0, F2) };
                else if (cube[(dimension / 2) * ix + (dimension - 1) * iy + Front] == cube[(dimension/2) * ix + (dimension / 2) * iz + Down])
                    lMouvementsMettreEnPlace = new List<(int, int, int)> { (1, 0, U_), (1, 0, R_), (1, 0, F), (1, 0, R) };
                else
                    Debug.LogError($"Wtf l'arete n'est pas sur une des 2 faces visibles (Front || Right)...");
                lMouvementsSolve.AddRange(lMouvementsMettreEnPlace);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsMettreEnPlace)
                {
                    cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
                }
                break;
            }
            cube = MouvementCubeEssai(cube, dimension, 0, Y, dimension);
            lMouvementsSolve.Add((dimension, 0, Y));
        }
        if (lMouvementsSolve.Count == 4) //Que des Y
            lMouvementsSolve.Clear();
        if (affichagesIntermediairesSolveur)
            Debug.Log($"Solve par algorithmes du {dimension}x{dimension}x{dimension} de la croix blanche (en bas) en {lMouvementsSolve.Count} mouvements : lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
        return lMouvementsSolve;
    }

    List<(int, int, int)> SolveCoinsBlancs(int[] cube0, int dimension)
    {
        /*Nécessite que la croix blanche soit en bas et bien faite*/
        List<(int, int, int)> lMouvementsSolve = new();
        int[] cube = (int[])cube0.Clone();

        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;

        for (int i=0; i<4; i++)
        {
            HashSet<int> sCouleursSommet = new();
            if (dimension == 2)
            {
                sCouleursSommet.Add(Down);
                if (i == 0)
                    sCouleursSommet.AddRange(new[] { Front, Left });
                else if (i == 1)
                    sCouleursSommet.AddRange(new[] { Right, Front });
                else if (i == 2)
                    sCouleursSommet.AddRange(new[] { Back, Right });
                if (i == 3)
                    sCouleursSommet.AddRange(new[] { Left, Back });
            }
            else
            {
                sCouleursSommet.Add(cube[dimension / 2 * ix + 0 * iy + dimension / 2 * iz + Down]);
                sCouleursSommet.Add(cube[dimension / 2 * ix + dimension / 2 * iy + 0 * iz + Front]);
                sCouleursSommet.Add(cube[(dimension - 1) * ix + dimension / 2 * iy + dimension / 2 * iz + Right]);
            }
            foreach ((int x, int y, int z) in new (int, int, int)[] { (0, 0, 0), (0, 0, dimension-1), (0, dimension - 1, 0), (0, dimension - 1, dimension - 1), (dimension - 1, 0, 0), (dimension - 1, 0, dimension - 1), (dimension - 1, dimension - 1, 0), (dimension - 1, dimension - 1, dimension - 1) })
            {
                int iCouleur = 0;
                bool bonSommet = true;
                int index = x * ix + y * iy + z * iz;
                for (int f=0; f<6; f++)
                {
                    if (cube[index + f] == -1)
                        continue;
                    if (!sCouleursSommet.Contains(cube[index + f]))
                    {
                        bonSommet = false;
                        break;
                    }
                    iCouleur++;
                }
                if (iCouleur != 3 && bonSommet)
                    Debug.LogAssertion($"Petite erreur....un sommet n'a plus 3 stickers...il en a {iCouleur} à (x, y, z) {(x, y, z)}");
                if (!bonSommet)
                    continue;

                if (x == dimension-1 && y == 0 && z == 0 && cube[x*ix + Down] == CouleurDown)
                    break;

                List<(int, int, int)> lMouvementsMettreEnHautADroite = new();
                if (y == 0)
                {
                    if (x == 0 && z == 0)
                        lMouvementsMettreEnHautADroite = new List<(int, int, int)>{ (1, 0, L_), (1, 0, U_), (1, 0, L)};
                    else if (x == 0 && z == dimension - 1)
                        lMouvementsMettreEnHautADroite = new List<(int, int, int)> { (1, 0, L), (1, 0, U2), (1, 0, L_) };
                    else if (x == dimension-1 && z == 0)
                        lMouvementsMettreEnHautADroite = new List<(int, int, int)> { (1, 0, F_), (1, 0, U), (1, 0, F) };
                    else
                        lMouvementsMettreEnHautADroite = new List<(int, int, int)> { (1, 0, B), (1, 0, U), (1, 0, B_) };
                }
                else
                {
                    if (x == 0 && z == 0)
                        lMouvementsMettreEnHautADroite = new List<(int, int, int)> { (1, 0, U_) };
                    else if (x == 0 && z == dimension - 1)
                        lMouvementsMettreEnHautADroite = new List<(int, int, int)> { (1, 0, U2) };
                    else if (x == dimension - 1 && z == 0)
                        lMouvementsMettreEnHautADroite = new List<(int, int, int)> { };
                    else
                        lMouvementsMettreEnHautADroite = new List<(int, int, int)> { (1, 0, U) };
                }
                lMouvementsSolve.AddRange(lMouvementsMettreEnHautADroite);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsMettreEnHautADroite)
                {
                    cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
                }

                List<(int, int, int)> lMouvementsMettreEnBasADroite = new();
                if (cube[(dimension - 1) * ix + (dimension - 1) * iy + 0 * iz + Front] == CouleurDown)
                    lMouvementsMettreEnBasADroite = new List<(int, int, int)> { (1, 0, U), (1, 0, R), (1, 0, U_), (1, 0, R_) };
                else if (cube[(dimension - 1) * ix + (dimension - 1) * iy + 0 * iz + Right] == CouleurDown)
                    lMouvementsMettreEnBasADroite = new List<(int, int, int)> { (1, 0, R), (1, 0, U), (1, 0, R_) };
                else if (cube[(dimension - 1) * ix + (dimension - 1) * iy + 0 * iz + Up] == CouleurDown)
                    lMouvementsMettreEnBasADroite = new List<(int, int, int)> { (1, 0, R), (1, 0, U2), (1, 0, R_), (1, 0, U_), (1, 0, R), (1, 0, U), (1, 0, R_) };
                else
                    Debug.LogError($"Wtf le coin blanc est pas sur une des 3 faces visibles...");
                lMouvementsSolve.AddRange(lMouvementsMettreEnBasADroite);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsMettreEnBasADroite)
                {
                    cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
                }
                break;
            }
            cube = MouvementCubeEssai(cube, dimension, 0, Y, dimension);
            lMouvementsSolve.Add((dimension, 0, Y));
        }
        if (lMouvementsSolve.Count == 4) //Que des Y
            lMouvementsSolve.Clear();
        if (affichagesIntermediairesSolveur)
            Debug.Log($"Solve par algorithmes du {dimension}x{dimension}x{dimension} des coins de la face blanche (en bas) en {lMouvementsSolve.Count} mouvements : lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
        return lMouvementsSolve;
    }

    List<(int, int, int)> SolveSecondeCouronneBlanche(int[] cube0, int dimension)
    {
        /*Nécessite que la face blanche soit en bas et bien faite*/
        List<(int, int, int)> lMouvementsSolve = new();

        int[] cube = (int[])cube0.Clone();

        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;

        for (int i = 0; i < 4; i++)
        {
            HashSet<int> sCouleursArete = new();
            sCouleursArete.Add(cube[dimension / 2 * ix + dimension / 2 * iy + 0 * iz + Front]);
            sCouleursArete.Add(cube[(dimension - 1) * ix + dimension / 2 * iy + dimension / 2 * iz + Right]);
            foreach ((int x, int y, int z) in new (int, int, int)[] { (0, dimension/2, 0), (dimension-1, dimension / 2, 0), (dimension-1, dimension / 2, dimension-1), (0, dimension / 2, dimension-1), (0, dimension-1, dimension / 2), (dimension / 2, dimension-1, 0), (dimension-1, dimension-1, dimension / 2), (dimension / 2, dimension-1, dimension-1) })
            {
                int iCouleur = 0;
                bool bonneArete = true;
                int index = x * ix + y * iy + z * iz;
                for (int f = 0; f < 6; f++)
                {
                    if (cube[index + f] == -1)
                        continue;
                    if (!sCouleursArete.Contains(cube[index + f]))
                    {
                        bonneArete = false;
                        break;
                    }
                    iCouleur++;
                }
                if (iCouleur != 2 && bonneArete)
                    Debug.LogAssertion($"Petite erreur....une arete n'a pas 2 stickers...elle en a {iCouleur} à (x, y, z) {(x, y, z)}");
                if (!bonneArete)
                    continue;

                
                if (x == dimension - 1 && y == dimension/2 && z == 0 && cube[x*ix + y*iy + z*iz + Front] == cube[(dimension/2)*ix + (dimension/2)*iy + Front])
                    break;

                List<(int, int, int)> lMouvementsMettreEnHautDevant = new();
                if (y == dimension/2)
                {
                    if (x == 0 && z == 0)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, F), (1, 0, U), (1, 0, F_), (1, 0, U_), (1, 0, F), (1, 0, U2), (1, 0, F_), (1, 0, U_), (1, 0, F), (1, 0, U2), (1, 0, F_), (1, 0, U_), (1, 0, F), (1, 0, U), (1, 0, F_) };
                    else if (x == 0 && z == dimension - 1)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, L), (1, 0, U), (1, 0, L_), (1, 0, U_), (1, 0, L), (1, 0, U2), (1, 0, L_), (1, 0, U_), (1, 0, L), (1, 0, U2), (1, 0, L_), (1, 0, U_), (1, 0, L), (1, 0, U), (1, 0, L_), (1, 0, U_) };
                    else if (x == dimension - 1 && z == 0)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U_), (1, 0, R), (1, 0, U2), (1, 0, R_), (1, 0, U_), (1, 0, R), (1, 0, U2), (1, 0, R_), (1, 0, U_), (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U) };
                    else
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, B), (1, 0, U), (1, 0, B_), (1, 0, U_), (1, 0, B), (1, 0, U2), (1, 0, B_), (1, 0, U_), (1, 0, B), (1, 0, U2), (1, 0, B_), (1, 0, U_), (1, 0, B), (1, 0, U), (1, 0, B_), (1, 0, U2) };
                }
                else
                {
                    if (x == dimension/2 && z == 0)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { };
                    else if (x == dimension-1 && z == dimension/2)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, U) };
                    else if (x == dimension/2 && z == dimension-1)
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, U2) };
                    else
                        lMouvementsMettreEnHautDevant = new List<(int, int, int)> { (1, 0, U_) };
                }
                lMouvementsSolve.AddRange(lMouvementsMettreEnHautDevant);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsMettreEnHautDevant)
                {
                    cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
                }

                List<(int, int, int)> lMouvementsMettreEnPlace = new();
                if (cube[(dimension/2)*ix + (dimension-1)*iy + Front] == cube[(dimension / 2) * ix + (dimension/2) * iy + Front])
                    lMouvementsMettreEnPlace = new List<(int, int, int)> { (1, 0, U), (1, 0, R), (1, 0, U_), (1, 0, R_), (1, 0, F), (1, 0, R_), (1, 0, F_), (1, 0, R) };
                else if (cube[(dimension / 2) * ix + (dimension - 1) * iy + Front] == cube[(dimension-1) * ix + (dimension / 2) * iy + (dimension/2)*iz + Right])
                    lMouvementsMettreEnPlace = new List<(int, int, int)> { (1, 0, U2), (1, 0, F_), (1, 0, U), (1, 0, F), (1, 0, R_), (1, 0, F), (1, 0, R), (1, 0, F_) };
                else
                    Debug.LogError($"Wtf l'arete n'est pas sur une des 2 faces visibles (Front || Right)...");
                lMouvementsSolve.AddRange(lMouvementsMettreEnPlace);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsMettreEnPlace)
                {
                    cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
                }
                break;
            }
            cube = MouvementCubeEssai(cube, dimension, 0, Y, dimension);
            lMouvementsSolve.Add((dimension, 0, Y));
        }
        if (lMouvementsSolve.Count == 4) //Que des Y
            lMouvementsSolve.Clear();
        if (affichagesIntermediairesSolveur)
            Debug.Log($"Solve par algorithmes du {dimension}x{dimension}x{dimension} de la 2nd couronne (en bas) en {lMouvementsSolve.Count} mouvements : lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
        return lMouvementsSolve;
    }

    List<(int, int, int)> SolveCroixJaune(int[] cube, int dimension)
    {
        /*Nécessite que le tout jusqu'aux F2L soit bien fait*/
        List<(int, int, int)> lMouvementsSolve = new();

        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;

        bool[] lStickers = new bool[4]; //Left, Front, Right, Back
        int nbBonsStickers = 0;
        (int, int, int)[] lPositions = new (int, int, int)[] { (0, dimension - 1, dimension / 2), (dimension / 2, dimension - 1, 0), (dimension - 1, dimension - 1, dimension / 2), (dimension / 2, dimension - 1, dimension - 1) };
        for (int iP = 0; iP < 4; iP++)
        {
            (int x, int y, int z) = lPositions[iP];
            int index = x * ix + y * iy + z * iz;
            lStickers[iP] = (cube[index + Up] == CouleurUp);
            nbBonsStickers += (lStickers[iP] ? 1 : 0);
        }

        if (nbBonsStickers == 0)
            lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, F), (1, 0, U), (1, 0, R), (1, 0, U_), (1, 0, R_), (1, 0, F_), (1, 0, U), (1, 0, F), (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U_), (1, 0, F_) });
        else if (nbBonsStickers == 1) //Parite
        {
            //Placer l'arete déjà orientée sur Left
            if (lStickers[1]) //Front
                lMouvementsSolve.Add((1, 0, U));
            if (lStickers[2]) //Right
                lMouvementsSolve.Add((1, 0, U2));
            if (lStickers[3]) //Back
                lMouvementsSolve.Add((1, 0, U_));
            //Parite
            lMouvementsSolve.AddRange(new List<(int, int, int)> { (dimensionCube / 2, 0, R), (1, 0, U2), (dimensionCube, 0, X), (dimensionCube / 2, 0, R), (1, 0, U2), (dimensionCube / 2, 0, R), (1, 0, U2), (dimensionCube / 2, 0, R_), (1, 0, U2), (dimensionCube / 2, 0, L), (1, 0, U2), (dimensionCube / 2, 0, R_), (1, 0, U2), (dimensionCube / 2, 0, R), (1, 0, U2), (dimensionCube / 2, 0, R_), (1, 0, U2), (dimensionCube / 2, 0, R_) });
            //forme 'L' mal mise (Left + Front)
            lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, U2), (1, 0, F), (1, 0, U), (1, 0, R), (1, 0, U_), (1, 0, R_), (1, 0, F_) });
        }
        else if (nbBonsStickers == 2)
        {
            if (lStickers[0] && lStickers[2]) //forme 'I' bien mise (Left + Right)
                lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, F), (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U_), (1, 0, F_) });
            else if (lStickers[1] && lStickers[3]) //forme 'I' mal mise (Front + Back)
                lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, U), (1, 0, F), (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U_), (1, 0, F_) });
            else if (lStickers[3] && lStickers[0]) //forme 'L' bien mise (Left + Back)
                lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, F), (1, 0, U), (1, 0, R), (1, 0, U_), (1, 0, R_), (1, 0, F_) });
            else if (lStickers[0] && lStickers[1]) //forme 'L' mal mise (Left + Front)
                lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, U), (1, 0, F), (1, 0, U), (1, 0, R), (1, 0, U_), (1, 0, R_), (1, 0, F_) });
            else if (lStickers[1] && lStickers[2]) //forme 'L' mal mise (Front + Right)
                lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, U2), (1, 0, F), (1, 0, U), (1, 0, R), (1, 0, U_), (1, 0, R_), (1, 0, F_) });
            else if (lStickers[2] && lStickers[3]) //forme 'L' mal mise (Right + Back)
                lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, U_), (1, 0, F), (1, 0, U), (1, 0, R), (1, 0, U_), (1, 0, R_), (1, 0, F_) });
        }
        else if (nbBonsStickers == 3) //Parite
        {
            //Placer l'arete parité sur Front
            if (!lStickers[0]) //Left
                lMouvementsSolve.Add((1, 0, U_));
            if (!lStickers[2]) //Right
                lMouvementsSolve.Add((1, 0, U));
            if (!lStickers[3]) //Back
                lMouvementsSolve.Add((1, 0, U2));
            //Parite
            lMouvementsSolve.AddRange(new List<(int, int, int)> { (dimensionCube / 2, 0, R), (1, 0, U2), (dimensionCube, 0, X), (dimensionCube / 2, 0, R), (1, 0, U2), (dimensionCube / 2, 0, R), (1, 0, U2), (dimensionCube / 2, 0, R_), (1, 0, U2), (dimensionCube / 2, 0, L), (1, 0, U2), (dimensionCube / 2, 0, R_), (1, 0, U2), (dimensionCube / 2, 0, R), (1, 0, U2), (dimensionCube / 2, 0, R_), (1, 0, U2), (dimensionCube / 2, 0, R_) });    
        }
        else if (nbBonsStickers != 4)
            Debug.LogError($"Wtf le nombres de stickers jaune sur la face Up ({nbBonsStickers}) n'est pas comforme !");

        if (affichagesIntermediairesSolveur)
            Debug.Log($"Solve par algorithmes du {dimension}x{dimension}x{dimension} de l'orientation des arêtes jaunes (en haut) en {lMouvementsSolve.Count} mouvements : lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
        return lMouvementsSolve;
    }

    List<(int, int, int)> SolvePlacementAretesJaune(int[] cube0, int dimension)
    {
        /*Nécessite que la 2nd couronne soit bien faite et que l'orientation des arêtes jaunes aussi
         Cas possibles (avec rotations) :
        - que 0 || 1 || 2 bien fait possible => position avec 1 bien fait puis algo
        - que 0 || 2 bien faits possible     => algo -> cas juste au dessus
        - que 0 || 4 bien fait possible      => rien à faire*/
        List<(int, int, int)> lMouvementsSolve = new();

        int[] cube = (int[])cube0.Clone();

        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;

        for (int i = 0; i < 8; i++)
        {
            int nbAretesBienPlacees = 0;
            int face1 = -1, face2 = -1;
            if (cube[(dimension - 1) * iy + dimension / 2 * iz + Left] == cube[dimension / 2 * iy + dimension / 2 * iz + Left])
            {
                nbAretesBienPlacees++;
                face1 = face2;
                face2 = Left;
            }
            if (cube[dimension / 2 * ix + (dimension - 1) * iy + Front] == cube[dimension / 2 * ix + dimension / 2 * iy + Front])
            {
                nbAretesBienPlacees++;
                face1 = face2;
                face2 = Front;
            }
            if (cube[(dimension - 1) * ix + (dimension - 1) * iy + dimension / 2 * iz + Right] == cube[(dimension - 1) * ix + dimension / 2 * iy + dimension / 2 * iz + Right])
            {
                nbAretesBienPlacees++;
                face1 = face2;
                face2 = Right;
            }
            if (cube[dimension / 2 * ix + (dimension - 1) * iy + (dimension - 1) * iz + Back] == cube[dimension / 2 * ix + dimension / 2 * iy + (dimension - 1) * iz + Back])
            {
                nbAretesBienPlacees++;
                face1 = face2;
                face2 = Back;
            }

            bool resolu = false;
            if (nbAretesBienPlacees == 4)
                resolu = true;
            else if (nbAretesBienPlacees == 1)
            {
                //1ere étape : déplacer le bon sticker sur Front avec son centre associé aussi sur Front
                (int nbCouches, int coucheDepart, int lettre) rotation = new();
                if (face2 == Left)
                    rotation = (dimension, 0, Y_);
                else if (face2 == Right)
                    rotation = (dimension, 0, Y);
                else if (face2 == Back)
                    rotation = (dimension, 0, Y2);
                lMouvementsSolve.Add(rotation);
                cube = MouvementCubeEssai(cube, rotation.nbCouches, rotation.coucheDepart, rotation.lettre, dimension);

                //2eme étape : algo
                List<(int, int, int)> lMouvementsPlacement = new();
                if (cube[(dimension - 1) * iy + dimension / 2 * iz + Left] == cube[(dimension - 1) * ix + dimension/2 * iy + dimension / 2 * iz + Right])
                    lMouvementsPlacement.AddRange(new List<(int, int, int)> { (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U), (1, 0, R), (1, 0, U2), (1, 0, R_) });
                else
                    lMouvementsPlacement.AddRange(new List<(int, int, int)> { (1, 0, R), (1, 0, U2), (1, 0, R_), (1, 0, U_), (1, 0, R), (1, 0, U_), (1, 0, R_) });
                lMouvementsSolve.AddRange(lMouvementsPlacement);

                resolu = true;
            }
            else if (nbAretesBienPlacees == 2 && ((face1 == Left && face2 == Right) || (face1 == Front && face2 == Back)))
            {
                List<(int, int, int)> lMouvementsCasChiant = new() { (1, 0, R), (1, 0, U2), (1, 0, R_), (1, 0, U_), (1, 0, R), (1, 0, U_), (1, 0, R_) };
                lMouvementsSolve.AddRange(lMouvementsCasChiant);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsCasChiant)
                {
                    cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
                }
            }
            if (resolu)
                break;

            cube = MouvementCubeEssai(cube, 1, 0, U, dimension);
            lMouvementsSolve.Add((1, 0, U));
        }

        if (affichagesIntermediairesSolveur)
            Debug.Log($"Solve par algorithmes du {dimension}x{dimension}x{dimension} du placement des arêtes jaunes (en haut) en {lMouvementsSolve.Count} mouvements : lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
        return lMouvementsSolve;
    }

    List<(int, int, int)> SolvePlacementCoinsJaune(int[] cube0, int dimension)
    {
        /*Nécessite que la 2nd couronne soit bien faite et que les arêtes jaunes aussi
         Cas possibles (sans rotations) :
        - 0 => algo au pif puis on retombe dans le cas en dessous
        - 1 => on le met à Front-Right et on fait un des 2 algos Niklas
        - 2 => PLL parity edge swap (2n)x(2n)x(2n)
        - 4 => résolu donc rien
        Pire cas : 0 -> 1 -> 2 -> 0 -> 1 -> 4 ==> 5 tours*/

        (int x, int y, int z, int face1, int face2, int faceUp, (int, int, int) positionCentre1, (int, int, int) positionCentre2, (int, int, int) positionCentreUp)[] lCoins = new[]
        {
            (0, dimension-1, 0, Left, Front, Up, (0, dimension/2, dimension/2), (dimension/2, dimension/2, 0), (dimension/2, dimension-1, dimension/2)),
            (dimension-1, dimension-1, 0, Front, Right, Up, (dimension/2, dimension/2, 0), (dimension-1, dimension/2, dimension/2), (dimension/2, dimension-1, dimension/2)),
            (dimension-1, dimension-1, dimension-1, Right, Back, Up, (dimension-1, dimension/2, dimension/2), (dimension/2, dimension/2, dimension-1), (dimension/2, dimension-1, dimension/2)),
            (0, dimension-1, dimension-1, Back, Left, Up, (dimension/2, dimension/2, dimension-1), (0, dimension/2, dimension/2), (dimension/2, dimension-1, dimension/2))
        };

        List<(int, int, int)> lMouvementsSolve = new();

        int[] cube = (int[])cube0.Clone();

        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;

        for (int _ = 0; _ < 5; _++)
        {
            int nbCoinsBienPlaces = 0;
            int faceGaucheDernierBonCoin = -1;
            for (int i = 0; i < 4; i++)
            {
                (int x, int y, int z, int face1, int face2, int faceUp, (int x, int y, int z) positionCentre1, (int x, int y, int z) positionCentre2, (int x, int y, int z) positionCentreUp) = lCoins[i];
                int index = x * ix + y * iy + z * iz;
                int c1 = cube[index + face1], c2 = cube[index + face2], c3 = cube[index + faceUp];
                int couleur1, couleur2;
                if (c1 == CouleurUp)
                    (couleur1, couleur2) = (c2, c3);
                else if (c2 == CouleurUp)
                    (couleur1, couleur2) = (c1, c3);
                else
                    (couleur1, couleur2) = (c1, c2);

                int couleurCentre1 = cube[positionCentre1.x * ix + positionCentre1.y * iy + positionCentre1.z * iz + face1];
                int couleurCentre2 = cube[positionCentre2.x * ix + positionCentre2.y * iy + positionCentre2.z * iz + face2];

                bool coinBienPlace = true;
                coinBienPlace &= (couleur1 == couleurCentre1 || couleur1 == couleurCentre2);
                coinBienPlace &= (couleur2 == couleurCentre1 || couleur2 == couleurCentre2);

                if (coinBienPlace)
                {
                    nbCoinsBienPlaces++;
                    faceGaucheDernierBonCoin = face1;
                }
            }

            if (nbCoinsBienPlaces == 4)
                break;
            else if (nbCoinsBienPlaces == 0)
            {
                List<(int, int, int)> lMouvementsCasChiant = new() { (1, 0, L_), (1, 0, U), (1, 0, R), (1, 0, U_), (1, 0, L), (1, 0, U), (1, 0, R_), (1, 0, U_) };
                lMouvementsSolve.AddRange(lMouvementsCasChiant);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsCasChiant)
                {
                    cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
                }
            }
            else if (nbCoinsBienPlaces == 1)
            {
                //Etape 1 : Déplacer le bon coin à Front-Droite
                (int nbCouches, int coucheDepart, int lettre) rotation = new();
                if (faceGaucheDernierBonCoin == Left)
                    rotation = (dimension, 0, Y_);
                else if (faceGaucheDernierBonCoin == Right)
                    rotation = (dimension, 0, Y);
                else if (faceGaucheDernierBonCoin == Back)
                    rotation = (dimension, 0, Y2);
                lMouvementsSolve.Add(rotation);
                cube = MouvementCubeEssai(cube, rotation.nbCouches, rotation.coucheDepart, rotation.lettre, dimension);

                //Etape 2 : Trouver si la rotation est horaire || anti-horaire puis faire Niklas
                (int x, int y, int z, int face1, int face2, int faceUp, (int x, int y, int z) positionCentre1, (int x, int y, int z) positionCentre2, (int x, int y, int z) positionCentreUp) = lCoins[0];
                int index = x * ix + y * iy + z * iz;
                int c1 = cube[index + face1], c2 = cube[index + face2], c3 = cube[index + faceUp];
                int sensHoraire = 0, sensAntiHoraire = 1;
                int sens = sensAntiHoraire;
                foreach (int c in new int[] { c1, c2, c3 })
                {
                    if (c == cube[dimension / 2 * iy + dimension / 2 * iz + Left])
                        sens = sensHoraire;
                }
                if (sens == sensHoraire)
                    lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, L_), (1, 0, U), (1, 0, R), (1, 0, U_), (1, 0, L), (1, 0, U), (1, 0, R_), (1, 0, U_) });
                else
                    lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, U), (1, 0, R), (1, 0, U_), (1, 0, L_), (1, 0, U), (1, 0, R_), (1, 0, U_), (1, 0, L) });
                break;
            }
            else if (nbCoinsBienPlaces == 2) //PLL Parity : T-Perm + Parity
            {
                List<(int, int, int)> lMouvementsPLLParity = new() { (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U_), (1, 0, R_), (1, 0, F), (1, 0, R2), (1, 0, U_), (1, 0, R_), (1, 0, U_), (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, F_), //T-Perm
                                                                     (dimensionCube/2-1, 1, R2), (1, 0, U2), (dimensionCube / 2 - 1, 1, R2), (dimensionCube/2, 0, U2), (dimensionCube / 2 - 1, 1, R2), (dimensionCube/2, 0, U2) };      //Parity
                lMouvementsSolve.AddRange(lMouvementsPLLParity);
                foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsPLLParity)
                {
                    cube = MouvementCubeEssai(cube, nbCouches, coucheDepart, lettre, dimension);
                }
            }
            else
                Debug.LogError($"Wtf le nombre de coins bien placés ({nbCoinsBienPlaces}) n'est pas normal !");
        }

        if (affichagesIntermediairesSolveur)
            Debug.Log($"Solve par algorithmes du {dimension}x{dimension}x{dimension} du placement des coins jaunes (en haut) en {lMouvementsSolve.Count} mouvements : lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
        return lMouvementsSolve;
    }

    List<(int, int, int)> SolveOrientationCoinsJaune(int[] cube, int dimension)
    {
        /*Nécessite que tout le cube soit résolu, sauf l'orientation des coins de la face jaune*/
        List<(int, int, int)> lMouvementsSolve = new();

        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;
        for (int i = 0; i < 4; i++)
        {
            if (cube[(dimension - 1) * ix + (dimension - 1) * iy + 0 * iz + Front] == CouleurUp)
                lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, D_), (1, 0, R_), (1, 0, D), (1, 0, R), (1, 0, D_), (1, 0, R_), (1, 0, D), (1, 0, R) });
            else if (cube[(dimension - 1) * ix + (dimension - 1) * iy + 0 * iz + Right] == CouleurUp)
                lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, R_), (1, 0, D_), (1, 0, R), (1, 0, D), (1, 0, R_), (1, 0, D_), (1, 0, R), (1, 0, D) });
            lMouvementsSolve.Add((1, 0, U));
            cube = MouvementCubeEssai(cube, 1, 0, U, dimension);
        }
        if (lMouvementsSolve.Count == 4) //que des U "inutiles"
            lMouvementsSolve.Clear();

        if (affichagesIntermediairesSolveur)
            Debug.Log($"Solve par algorithmes du {dimension}x{dimension}x{dimension} de l'orientation des coins jaunes (en haut) en {lMouvementsSolve.Count} mouvements : lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
        return lMouvementsSolve;
    }

    List<(int, int, int)> SolveOrientationCube(int[] cube, int dimension)
    {
        /*Nécessite que le cube soit résolu, mais pas dans la bonne orientation (Y)*/
        List<(int, int, int)> lMouvementsSolve = new();

        int ix = dimension * dimension * 6, iy = dimension * 6;

        int couleur = cube[dimension / 2 * ix + dimension / 2 * iy + Front];
        if (couleur == Left)
            lMouvementsSolve.Add((dimension, 0, Y));
        else if (couleur == Right)
            lMouvementsSolve.Add((dimension, 0, Y_));
        else if (couleur == Back)
            lMouvementsSolve.Add((dimension, 0, Y2));

        if (affichagesIntermediairesSolveur)
            Debug.Log($"Solve par algorithmes du {dimension}x{dimension}x{dimension} de l'orientation du cube (Front Bleu, Down Blanc, Right Rouge) en {lMouvementsSolve.Count} mouvements : lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
        return lMouvementsSolve;
    }

    List<(int, int, int)> SolveCouronneJaune222(int[] cube, int dimension)
    {
        List<(int, int, int)> lMouvementsSolve = new();

        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;
        List<int> lPareils = new();
        for (int i = 0; i < 4; i++)
        {
            if (cube[0 * ix + (dimension - 1) * iy + 0 * iz + Front] == cube[(dimension - 1) * ix + (dimension - 1) * iy + 0 * iz + Front])
            {
                lPareils.Add(i);
            }
            cube = MouvementCubeEssai(cube, 1, 0, U, dimension);
        }

        if (affichagesIntermediairesSolveur)
            Debug.Log($"lPareils = {string.Join(" - ", lPareils)}");
        if (lPareils.Count == 0) //Y-perm
        {
            int _ = 0;
            while (cube[0 * ix + 0 * iy + 0 * iz + Front] != cube[0 * ix + (dimension - 1) * iy + 0 * iz + Front])
            {
                cube = MouvementCubeEssai(cube, 1, 0, U, dimension);
                cube = MouvementCubeEssai(cube, dimension, 0, Y_, dimension);
                lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, U), (dimension, 0, Y_) });
                if (++_ > 10)
                {
                    Debug.LogError("Trop d'itérations dans le while de la T-perm");
                    break;
                }
            }
            lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, R), (1, 0, U_), (1, 0, R_), (1, 0, U_), (1, 0, F2), (1, 0, U_), (1, 0, R), (1, 0, U), (1, 0, R_), (1, 0, U), (1, 0, F2) });
        }
        else if (lPareils.Count == 1) //T-perm
        {
            for (int i = 0; i < (lPareils[0] + 1) % 4; i++)
            {
                cube = MouvementCubeEssai(cube, 1, 0, U, dimension);
                lMouvementsSolve.Add((1, 0, U));
            }
            int _ = 0;
            while (cube[0 * ix + 0 * iy + 0 * iz + Front] != cube[0 * ix + (dimension - 1) * iy + 0 * iz + Front] || cube[0 * ix + 0 * iy + (dimension - 1) * iz + Left] != cube[0 * ix + (dimension - 1) * iy + (dimension - 1) * iz + Left])
            {
                cube = MouvementCubeEssai(cube, 1, 0, U, dimension);
                cube = MouvementCubeEssai(cube, dimension, 0, Y_, dimension);
                lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, U), (dimension, 0, Y_) });
                if (++_ > 10)
                {
                    Debug.LogError("Trop d'itérations dans le while de la T-perm");
                    break;
                }
            }
            lMouvementsSolve.AddRange(new List<(int, int, int)> { (1, 0, R_), (1, 0, F), (1, 0, R), (1, 0, F_), (1, 0, R), (1, 0, U2), (1, 0, R_), (1, 0, U), (1, 0, R), (1, 0, U2), (1, 0, R_) });
        }
        else if (lPareils.Count == 4)
        {
            int _=0;
            while (cube[Front] != cube[(dimension - 1) * iy + Front])
            {
                cube = MouvementCubeEssai(cube, 1, 0, U, dimension);
                lMouvementsSolve.Add((1, 0, U));
                if (++_ > 10)
                {
                    Debug.LogError("Trop d'itérations dans le while de la T-perm");
                    break;
                }
            }
        }
        else
            Debug.LogAssertion($"lPareils.Count = {lPareils.Count} ({string.Join(" - ", lPareils)} => incohérent !");

        if (affichagesIntermediairesSolveur)
            Debug.Log($"Solve par algorithmes du {dimension}x{dimension}x{dimension} de la couronne jaune (en haut) en {lMouvementsSolve.Count} mouvements : lMouvementsSolve {string.Join(' ', lMouvementsSolve)}");
        return lMouvementsSolve;
    }
}