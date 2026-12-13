using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public partial class RubiksCubeHolder
{
    (List<(int, int, int)>[], (string, float)[]) Solve111(Dictionary<string, float> dicoDtRecherche, int[] cubeEtat, int dimension)
    {
        List<(string, float)> lDt = new();
        List<List<(int, int, int)>> lMouvementsSolve1112D = new();
        float tempsDebut;

        if (solveParTable)
        {
            if (lMeilleursMouvements111 == null)
            {
                if (!File.Exists(cheminTable111))
                {
                    tempsDebut = Time.realtimeSinceStartup;
                    CreerTableOptimale111();
                    lMouvementsSolve1112D.Add(new());
                    lDt.Add(("Création Table 1x1x1", Time.realtimeSinceStartup - tempsDebut));
                }
                tempsDebut = Time.realtimeSinceStartup;
                using (BinaryReader reader = new(File.OpenRead(cheminTable111)))
                {
                    int nbEtats = reader.ReadInt32();
                    if (nbEtats == 24)
                    {
                        lMeilleursMouvements111 = new int[24];
                        for (int i=0; i<24; i++)
                        {
                            lMeilleursMouvements111[i] = reader.ReadInt32();
                        }
                    }
                    else
                        Debug.LogError($"La table 111 a {nbEtats} / 24 états => résolution impossible !!");
                }
                lMouvementsSolve1112D.Add(new()); 
                lDt.Add(("Chargement Table 1x1x1", Time.realtimeSinceStartup - tempsDebut));            
            }
            if (lMeilleursMouvements111 != null)
            {
                tempsDebut = Time.realtimeSinceStartup;
                List<(int, int, int)> lMouvementsSolve = new();
                int cleEtat = IndexEtatOrientation111(cubeEtat);
                while (true)
                {
                    int mouvement = lMeilleursMouvements111[cleEtat];
                    if (mouvement == RESOLU)
                        break;
                    cubeEtat = MouvementCubeEssai(cubeEtat, 1, 0, mouvement, 1);
                    lMouvementsSolve.Add((1, 0, mouvement));
                    cleEtat = IndexEtatOrientation111(cubeEtat);
                }
                lMouvementsSolve1112D.Add(lMouvementsSolve);
                lDt.Add(("Orientation Cube Par Table", Time.realtimeSinceStartup - tempsDebut));
            }
        }
        else
        {

            List<(int, int, int)> lMouvementsEtape = new();

            tempsDebut = Time.realtimeSinceStartup;
            List<(int, int, int)> lMouvementsUtiles = new();
            for (int lettre = X; lettre <= Z2; lettre++)
            {
                lMouvementsUtiles.Add((1, 0, lettre));
            }
            lMouvementsSolve1112D.Add(new());
            lDt.Add(("Creation Mouvements", Time.realtimeSinceStartup - tempsDebut));

            tempsDebut = Time.realtimeSinceStartup;
            lMouvementsEtape = SolveOrientationCentreBlanc(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolve1112D.Add(lMouvementsEtape);
            lDt.Add(("Orientation Face Blanche", Time.realtimeSinceStartup - tempsDebut));

            tempsDebut = Time.realtimeSinceStartup;
            lMouvementsEtape = SolveOrientationCube(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolve1112D.Add(lMouvementsEtape);
            lDt.Add(("Orientation Cube", Time.realtimeSinceStartup - tempsDebut));
        }

        return (lMouvementsSolve1112D.ToArray(), lDt.ToArray());
    }




    int[] lMeilleursMouvements111 = null;
    string cheminTable111;
    (int, int, int)[] lCoins111 =
    {
        (Front, Right, Up),
        (Front, Up, Left),
        (Front, Left, Down),
        (Front, Down, Right),
        (Back, Left, Up),
        (Back, Up, Right),
        (Back, Right, Down),
        (Back, Down, Left)
    };

    int IndexEtatOrientation111(int[] cube)
    {
        int masque = ((1 << Left) | (1 << Back) | (1 << Down));
        for (int i=0; i<8; i++)
        {
            (int i1, int i2, int i3) = lCoins111[i];
            (int c1, int c2, int c3) = (cube[i1], cube[i2], cube[i3]);
            if (((1 << c1) | (1 << c2) | (1 << c3)) == masque)
            {
                int orientation = (c1 == Up || c1 == Down ? 0 : c2 == Up || c2 == Down ? 1 : 2);
                return 3 * i + orientation;
            }
        }
        Debug.LogError($"Wtf le cube {string.Join(" ", cube)} n'a pas d'index 111 valide !");
        return -1;
    }

    public void CreerTableOptimale111()
    {      
        if (File.Exists(cheminTable111))
        {
            using (BinaryReader reader = new(File.OpenRead(cheminTable111)))
            {
                if (reader.ReadInt32() == 24)
                    return;
            }
        }

        int dimensionCubeAvant = dimensionCube;
        dimensionCube = 1;
        CreerCube(creationForcee: true);
        int[] cube0 = CubeCubiesToCubeEtat(cubeCubies, 1);
        int[] lMeilleursMouvements = new int[24]; //INCONNU : pas visité || RESOLU : résolu || X <= Z2 : meilleurMouvement
        Array.Fill(lMeilleursMouvements, INCONNU);
        lMeilleursMouvements[IndexEtatOrientation111(cube0)] = RESOLU;
        Queue<int[]> file = new();
        file.Enqueue(cube0);
        List<int> lMouvementsAutorisesBFS = new() { X, X_, X2, Y, Y_, Y2, Z, Z_, Z2 };

        while (file.Count > 0)
        {
            int[] cube = file.Dequeue();
            foreach (int lettre in lMouvementsAutorisesBFS)
            {
                int[] cube2 = MouvementCubeEssai(cube, 1, 0, lettre, 1);
                int index = IndexEtatOrientation111(cube2);
                if (lMeilleursMouvements[index] == INCONNU)
                {
                    lMeilleursMouvements[index] = lMouvements[lettre].mouvementOppose;
                    file.Enqueue(cube2);
                }
            }
        }

        using (BinaryWriter writer = new(File.Open(cheminTable111, FileMode.Create)))
        {
            writer.Write(lMeilleursMouvements.Length);
            foreach (int mouvement in lMeilleursMouvements)
            {
                writer.Write(mouvement);
            }
        }

        dimensionCube = dimensionCubeAvant;
        CreerCube(creationForcee: true);
    }
}