using System.Collections.Generic;
using UnityEngine;

public partial class RubiksCubeHolder
{
    (List<(int, int, int)>[], (string, float)[]) SolveNNN(Dictionary<string, float> dicoDtRecherche, int[] cubeEtat, int dimension)
    {
        (string, float)[] lDt = new (string, float)[12];
        List<(int, int, int)>[] lMouvementsSolveNNN2D = new List<(int, int, int)>[lDt.Length];

        float tempsDebut = Time.realtimeSinceStartup;
        List<(int, int, int)> lMouvementsUtiles = new(), lRotationsUtiles = new(), lMouvementsRotationsUtiles = new();
        foreach ((int nbCouches, int coucheDepart, int lettre) in MouvementsAutorises(dimension))
        {
            if (lettre < X)
                lMouvementsUtiles.Add((nbCouches, coucheDepart, lettre));
            else
                lRotationsUtiles.Add((nbCouches, coucheDepart, lettre));
            lMouvementsRotationsUtiles.Add((nbCouches, coucheDepart, lettre));
        }
        lDt[0] = ("Creation Mouvements", Time.realtimeSinceStartup - tempsDebut);
        lMouvementsSolveNNN2D[0] = new();

        bool passageAProchainEtape = true;

        tempsDebut = Time.realtimeSinceStartup;
        if (passageAProchainEtape)//Etape 1 : Faire les centres par réduction
        {
            List<(int, int, int)> lMouvementsEtape = SolveCentres(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolveNNN2D[1] = lMouvementsEtape;
            bool etapeResolue = (solveSansCheck || HeuristiqueCentres(cubeEtat, dimension) == 0);
            passageAProchainEtape &= etapeResolue;
        }
        lDt[1] = ("Centres", Time.realtimeSinceStartup - tempsDebut);

        tempsDebut = Time.realtimeSinceStartup;
        if (passageAProchainEtape)//Etape 2 : Remettre le centre blanc en Down
        {
            List<(int, int, int)> lMouvementsEtape = SolveOrientationCentreBlanc(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolveNNN2D[2] = lMouvementsEtape;
            bool etapeResolue = (solveSansCheck || HeuristiqueCentreBlancEnBas(cubeEtat, dimension) == 0);
            passageAProchainEtape &= etapeResolue;
        }
        lDt[2] = ("Orientation Centre Blanc", Time.realtimeSinceStartup - tempsDebut);

        tempsDebut = Time.realtimeSinceStartup;
        if (passageAProchainEtape)//Etape 3 : Faire les arêtes par réduction
        {
            List<(int, int, int)> lMouvementsEtape = SolveAretes(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolveNNN2D[3] = lMouvementsEtape;
            bool etapeResolue = (solveSansCheck || HeuristiqueAretes(cubeEtat, dimension) == 0);
            passageAProchainEtape &= etapeResolue;
        }
        lDt[3] = ("Aretes", Time.realtimeSinceStartup - tempsDebut);

        tempsDebut = Time.realtimeSinceStartup;
        if (passageAProchainEtape)//Etape 2 : Croix Blanche
        {
            List<(int, int, int)> lMouvementsEtape = SolveCroixBlanche(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolveNNN2D[4] = lMouvementsEtape;
            bool etapeResolue = (solveSansCheck || HeuristiqueCroixBlancsEnBas(cubeEtat, dimension) == 0);
            passageAProchainEtape &= etapeResolue;
        }
        lDt[4] = ("Croix Blanche", Time.realtimeSinceStartup - tempsDebut);

        tempsDebut = Time.realtimeSinceStartup;
        if (passageAProchainEtape)//Etape 3 : Coins Blancs
        {
            List<(int, int, int)> lMouvementsEtape = SolveCoinsBlancs(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolveNNN2D[5] = lMouvementsEtape;
            bool etapeResolue = (solveSansCheck || HeuristiqueFace(cubeEtat, dimension, CouleurDown, Down) == 0);
            passageAProchainEtape &= etapeResolue;
        }
        lDt[5] = ("Face Blanche", Time.realtimeSinceStartup - tempsDebut);

        tempsDebut = Time.realtimeSinceStartup;
        if (passageAProchainEtape)//Etape 4 : 2nd Couronne
        {
            List<(int, int, int)> lMouvementsEtape = SolveSecondeCouronneBlanche(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolveNNN2D[6] = lMouvementsEtape;
            bool etapeResolue = (solveSansCheck || HeuristiqueSecondeCouronneBlanche(cubeEtat, dimension) == 0);
            passageAProchainEtape &= etapeResolue;
        }
        lDt[6] = ("F2L", Time.realtimeSinceStartup - tempsDebut);

        tempsDebut = Time.realtimeSinceStartup;
        if (passageAProchainEtape)//Etape 5 : Croix Jaune
        {
            List<(int, int, int)> lMouvementsEtape = SolveCroixJaune(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolveNNN2D[7] = lMouvementsEtape;
            bool etapeResolue = (solveSansCheck || HeuristiqueCroixJauneEnHautSansPlacement(cubeEtat, dimension) == 0);
            passageAProchainEtape &= etapeResolue;
        }
        lDt[7] = ("Croix Jaune", Time.realtimeSinceStartup - tempsDebut);

        tempsDebut = Time.realtimeSinceStartup;
        if (passageAProchainEtape)//Etape 6 : Aretes Jaune
        {
            List<(int, int, int)> lMouvementsEtape = SolvePlacementAretesJaune(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolveNNN2D[8] = lMouvementsEtape;
            bool etapeResolue = (solveSansCheck || HeuristiqueCroixJauneEnHaut(cubeEtat, dimension) == 0);
            passageAProchainEtape &= etapeResolue;
        }
        lDt[8] = ("Placement Aretes Jaune", Time.realtimeSinceStartup - tempsDebut);

        tempsDebut = Time.realtimeSinceStartup;
        if (passageAProchainEtape)//Etape 7 : Placement des Coins Jaunes
        {
            List<(int, int, int)> lMouvementsEtape = SolvePlacementCoinsJaune(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolveNNN2D[9] = lMouvementsEtape;
            bool etapeResolue = (solveSansCheck || HeuristiquePlacementCoinsJaunesSansOrientation(cubeEtat, dimension) == 0);
            passageAProchainEtape &= etapeResolue;
        }
        lDt[9] = ("Placement Coins Jaunes", Time.realtimeSinceStartup - tempsDebut);

        tempsDebut = Time.realtimeSinceStartup;
        if (passageAProchainEtape)//Etape 8 : Orientation des Coins Jaunes
        {
            List<(int, int, int)> lMouvementsEtape = SolveOrientationCoinsJaune(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolveNNN2D[10] = lMouvementsEtape;
            bool etapeResolue = (solveSansCheck || HeuristiqueCouronneJauneEnHaut(cubeEtat, dimension) == 0);
            passageAProchainEtape &= etapeResolue;
        }
        lDt[10] = ("Orientation Coins Jaunes", Time.realtimeSinceStartup - tempsDebut);

        tempsDebut = Time.realtimeSinceStartup;
        if (passageAProchainEtape)//Etape 9 : Orientation des Coins Jaunes
        {
            List<(int, int, int)> lMouvementsEtape = SolveOrientationCube(cubeEtat, dimension);
            foreach ((int nbCouches, int coucheDepart, int lettre) in lMouvementsEtape)
            {
                cubeEtat = MouvementCubeEssai(cubeEtat, nbCouches, coucheDepart, lettre, dimension);
            }
            lMouvementsSolveNNN2D[11] = lMouvementsEtape;
            bool etapeResolue = (solveSansCheck || HeuristiqueCube(cubeEtat, dimension) == 0);
            passageAProchainEtape &= etapeResolue;
        }
        lDt[11] = ("Orientation Cube", Time.realtimeSinceStartup - tempsDebut);


        return (lMouvementsSolveNNN2D, lDt);
    }
}