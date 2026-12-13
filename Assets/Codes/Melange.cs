using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;
using System.Linq;

public partial class RubiksCubeHolder
{
    int nbMouvementsMelange = 0;

    public void MelangerCube()
    {
        List<(int, int, int)> lMouvements = MouvementsMelange(nbMouvementsMelange);
        lMouvementsAFaire2D.Add(("", blocMelange, lMouvements.Count, lMouvements));
    }

    List<(int, int, int)> MouvementsMelange(int nbMouvements)
    {
        List<(int nbCouches, int coucheDepart, int lettre)> lMouvementsAutorisesMelange = new();
        foreach (var (nbCouches, coucheDepart, lettre) in lMouvementsAutorises)
        {
            if (lettre < X || dimensionCube == 1)
                lMouvementsAutorisesMelange.Add((nbCouches, coucheDepart, lettre));
        }

        List<(int, int, int)> lMouvementsMelange = new();
        int nbMouvementsAutorises = lMouvementsAutorisesMelange.Count;
        int ancienneLettre = -1, nouvelleLettre = -1;
        int iMouvement;
        for (int i = 0; i < nbMouvements; i++)
        {
            while (true)
            {
                iMouvement = UnityEngine.Random.Range(0, nbMouvementsAutorises);
                nouvelleLettre = lMouvementsAutorisesMelange[iMouvement].lettre;
                if (ancienneLettre == -1 || Axe(lMouvements[ancienneLettre].typeRotation) != Axe(lMouvements[nouvelleLettre].typeRotation))
                    break;
            }
            lMouvementsMelange.Add(lMouvementsAutorisesMelange[iMouvement]);
            ancienneLettre = nouvelleLettre;
        }
        return lMouvementsMelange;
    }

    public void TesterMelangeur()
    {
        int dimensionCubeAvant = dimensionCube;
        float tempsDebut;
        (float, float, int)[] lDataMelanges = new (float, float, int)[dimensionMaxTestMelangeur - dimensionMinTestMelangeur + 1];
        for (int dimension = dimensionMinTestMelangeur; dimension <= dimensionMaxTestMelangeur; dimension++)
        {
            dimensionCube = dimension;
            tempsDebut = Time.realtimeSinceStartup;
            int nbMelanges;
            for (nbMelanges = 1; Time.realtimeSinceStartup - tempsDebut < nbSecondesMaxTestMelangeur; nbMelanges++)
            {
                CreerCube(creationForcee: true);
                foreach ((int nbCouches, int coucheDepart, int lettre) in MouvementsMelange(nbMouvementsMelange))
                {
                    MAJMouvement(nbCouches, coucheDepart, lettre, false);
                }
            }
            float dt = Time.realtimeSinceStartup - tempsDebut;
            lDataMelanges[dimension - dimensionMinTestMelangeur] = (dt, dt / nbMelanges, nbMouvementsMelange);
        }
        string texte = $"Test du Mélangeur des dimensions {dimensionMinTestMelangeur} à {dimensionMaxTestMelangeur} (max {nbSecondesMaxTestMelangeur}s / dimension) : \n";
        for (int i = 0; i < dimensionMaxTestMelangeur - dimensionMinTestMelangeur + 1; i++)
        {
            (float tempsTotal, float tempsParSolve, int nbMouvementsMelangeDimension) = lDataMelanges[i];
            texte += $"    - dimension {i + dimensionMinTestMelangeur} : {AffichageTemps((int)(1_000_000 * tempsParSolve))} / scramble de {nbMouvementsMelangeDimension} mouvements (total : {AffichageTemps((int)(1_000_000 * tempsTotal))})\n";
        }
        Debug.Log($"{texte}");
        System.IO.File.WriteAllText(System.IO.Path.Combine(cheminEcriture, "lResultatsTestMelangeur.txt"), texte);
        dimensionCube = dimensionCubeAvant;
        CreerCube(creationForcee: true);
    }

    void MAJNbCoupsMelange()
    {
        nbMouvementsMelange = dimensionCube switch
        {
            1 => 3,
            2 => 11,
            3 => 25,
            _ => 20 * (dimensionCube - 2)
        };
        MAJTexteMelange();
    }

    [ContextMenu("CubeInACube")]
    public void CubeInACubeInACubePattern(){
        List<List<(int, int, int)>> lMouvements2D = new();
        int nbMouvementsTotal = 0;
        for (int nbCouches = 1; nbCouches <= dimensionCube/2; nbCouches++)
        {
            List<(int, int, int)> lMouvements = new() { (nbCouches, 0, U_), (nbCouches, 0, L_), (nbCouches, 0, U_), (nbCouches, 0, F_), (nbCouches, 0, R2), (nbCouches, 0, B_), (nbCouches, 0, R), (nbCouches, 0, F), (nbCouches, 0, U), (nbCouches, 0, B2), (nbCouches, 0, U), (nbCouches, 0, B_), (nbCouches, 0, L), (nbCouches, 0, U_), (nbCouches, 0, F), (nbCouches, 0, U), (nbCouches, 0, R), (nbCouches, 0, F_) };
            nbMouvementsTotal += lMouvements.Count;
            lMouvements2D.Add(lMouvements);
        }
        if (dimensionCube%2 == 0)
        {
            int nbCouches = dimensionCube/2;
            List<(int, int, int)> lMouvements = new() { (nbCouches, 0, U_), (nbCouches, 0, L_), (nbCouches, 0, U_), (nbCouches, 0, F_), (nbCouches, 0, R2), (nbCouches, 0, B_), (nbCouches, 0, R), (nbCouches, 0, F), (nbCouches, 0, U), (nbCouches, 0, B2), (nbCouches, 0, U), (nbCouches, 0, B_), (nbCouches, 0, L), (nbCouches, 0, U_), (nbCouches, 0, F), (nbCouches, 0, U), (nbCouches, 0, R), (nbCouches, 0, F_) };
            nbMouvementsTotal += lMouvements.Count;
            lMouvements2D.Add(lMouvements);
        }
        for (int i=0; i<lMouvements2D.Count; i++)
        {
            lMouvementsAFaire2D.Add(($"Cube in a Cube Pattern ({i+1})", blocMelange, nbMouvementsTotal, lMouvements2D[i]));
        }
    }
};