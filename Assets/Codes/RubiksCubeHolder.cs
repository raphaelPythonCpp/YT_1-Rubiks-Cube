using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public partial class RubiksCubeHolder : MonoBehaviour
{
    const int Front = 0, Back = 1, Right = 2, Left = 3, Up = 4, Down = 5;
    const int CouleurFront = Front, CouleurBack = Back, CouleurRight = Right, CouleurLeft = Left, CouleurUp = Up, CouleurDown = Down, CouleurCubeCentral = 6;
    const int F = 0, F_ = 1, F2 = 2,
              B = 3, B_ = 4, B2 = 5,
              R = 6, R_ = 7, R2 = 8,
              L = 9, L_ = 10, L2 = 11,
              U = 12, U_ = 13, U2 = 14,
              D = 15, D_ = 16, D2 = 17,
              X = 18, X_ = 19, X2 = 20,
              Y = 21, Y_ = 22, Y2 = 23,
              Z = 24, Z_ = 25, Z2 = 26,
              M = 27, M_ = 28, M2 = 29,
              E = 30, E_ = 31, E2 = 32,
              S = 33, S_ = 34, S2 = 35;
    const int RESOLU = -1, INCONNU = -2;
    readonly string cheminEcriture = System.IO.Directory.GetParent(Application.dataPath).FullName;

    Dictionary<string, object> dicoVariables = new();

    public enum Langues { Francais = 0, Anglais = 1, Chinois = 2 }
    public Langues langueSysteme; Langues langueSystemeAvant;

    public Camera cameraVisuelle;

    GameObject cube;
    Cubie[] cubeCubies;

    const int dimensionMaxCube = 50;
    [Space]
    [Header("CUBE")]
    [UnityEngine.Range(1, dimensionMaxCube)] public int dimensionCube; int dimensionCubeAvant = -1;
    [UnityEngine.Range(1f, 10f)] public float ecartementCubies; float ecartementCubiesAvant = -1;
    [UnityEngine.Range(1f, 100f)] public float tailleCube; float tailleCubeAvant = -1;
    [UnityEngine.Range(-50f, 50f)] public float xCube; float xCubeAvant = -1;
    [UnityEngine.Range(-50f, 50f)] public float yCube; float yCubeAvant = -1;
    [UnityEngine.Range(-50f, 50f)] public float zCube; float zCubeAvant = -1;
    [UnityEngine.Range(-90f, 90f)] public float xOrientationCube; float xOrientationCubeAvant = -1;
    [UnityEngine.Range(-90f, 90f)] public float yOrientationCube; float yOrientationCubeAvant = -1;
    [UnityEngine.Range(-90f, 90f)] public float zOrientationCube; float zOrientationCubeAvant = -1;
    [UnityEngine.Range(1, dimensionMaxCube)] public int dimensionMaxCubeComplet; int dimensionMaxCubeCompletAvant = -1;

    [Space]
    [Header("CUBIES")]
    [UnityEngine.Range(0f, 1f)] public float couvrementStickers; float couvrementStickersAvant = -1;
    float offsetStickers;
    [UnityEngine.Range(0f, 2f)] public float epaisseurStickers; float epaisseurStickersAvant = -1;
    public Color[] lCouleurs = { Color.blue, Color.green, Color.red, Color.orange, Color.yellow, Color.white, Color.black };
    Color[] lCouleursAvant = null;

    public enum TypesVisibilite { Invisible, SemiVisible, Visible };
    public TypesVisibilite visibiliteCubeNoirCentralCubies; TypesVisibilite? visibiliteCubeNoirCentralCubiesAvant = null;
    public bool modeAutoTailleCubiesExterieurs; bool modeAutoTailleCubiesExterieursAvant = false;
    [UnityEngine.Range(1, dimensionMaxCube/2)] public float tailleCubiesExterieurs; float tailleCubiesExterieursAvant = -1;

    const int vitesseMouvementsMax = 1000;
    [Space]
    [Header("MOUVEMENTS")]
    public bool filtrageMouvements;
    [UnityEngine.Range(0f, vitesseMouvementsMax)] public int vitesseMouvements;
    [UnityEngine.Range(0f, 2f)] public float deltaTempsMouvements; float deltaTempsMouvementsActuelle = -1;
    const int nbMouvementsParFrameMax = 101;
    [UnityEngine.Range(1, nbMouvementsParFrameMax)] public int nbMouvementsParFrame;
    int coucheProchainMouvement;
    public GameObject texteProchainsMouvements, texteProchainMouvement, texteDernierMouvement, flecheDernierMouvement, texteBloc, boutonPause, boutonPlay;

    public enum ModesExplorations { A_Star, IDA_Star };
    [Space]
    [Header("SOLVER")]
    public ModesExplorations modeExploration;
    [UnityEngine.Range(0f, 3600f)] public float nbSecondesMinTestSolver;
    [UnityEngine.Range(1, 100000)] public int nbTestsSolver, nbTestsMaxSolver;
    [UnityEngine.Range(1, 50_000)] public int nbIterationsCouronneBlanche;
    [UnityEngine.Range(1, 50_000)] public int nbIterationsOrientationFaceBlanche;
    [UnityEngine.Range(1, 50_000)] public int nbIterationsOrientationCubeFinal;
    [UnityEngine.Range(1, dimensionMaxCube)] public int dimensionMinMegaTestSolver;
    [UnityEngine.Range(1, dimensionMaxCube)] public int dimensionMaxMegaTestSolver;
    public bool affichagesIntermediairesSolveur;
    public bool cleVersionON3;
    public bool solveParTable;
    public bool solveSansCheck;
    public GameObject texteBoutonSolve, texteBoutonTestSolver, texteBoutonMegaTestSolver;

    [Space]
    [Header("MELANGE")]
    [UnityEngine.Range(0.1f, 100)] public float nbSecondesMaxTestMelangeur;
    [UnityEngine.Range(1, dimensionMaxCube)] public int dimensionMinTestMelangeur;
    [UnityEngine.Range(1, dimensionMaxCube)] public int dimensionMaxTestMelangeur;
    public GameObject texteBoutonMelange, texteBoutonTestMelangeur;

    [Space]
    [Header("PATRON")]
    public GameObject patron;
    public GameObject prefabStickersPatron;
    GameObject[][] patronStickers;
    [UnityEngine.Range(0f, 200f)] public float ecartementFaces; float ecartementFacesAvant = -1;
    [UnityEngine.Range(1f, 500f)] public float taillePatron; float taillePatronAvant = -1;
    [UnityEngine.Range(-1000f, 1000f)] public float xPatron; float xPatronAvant = -1;
    [UnityEngine.Range(-1000f, 1000f)] public float yPatron; float yPatronAvant = -1;

    [Space]
    [Header("LOGOS")]
    public GameObject imageLogo1;
    public GameObject imageLogo2;
    public Sprite[] lLogos;
    [UnityEngine.Range(0, 4)] public int iPaireLogos; int iPaireLogosAvant = -1;

    [Space]
    [Header("DRAG")]
    [UnityEngine.Range(1f, 100f)] public float vitesseDrag;

    [Space]
    [Header("HISTOGRAMME")]
    public UnityEngine.UI.Slider[] lSlidersHistogrammes;
    public GameObject[] lTextesFacesHistogrammes;

    [Space]
    [Header("COLORIAGE")]
    [UnityEngine.Range(0f, 1f)] public float intensite; float intensiteAvant;
    [UnityEngine.Range(-3f, 3f)] public float intensiteR; float intensiteRAvant;
    [UnityEngine.Range(0f, 1f)] public float debutIntensiteR; float debutIntensiteRAvant;
    [UnityEngine.Range(-3f, 3f)] public float intensiteG; float intensiteGAvant;
    [UnityEngine.Range(0f, 1f)] public float debutIntensiteG; float debutIntensiteGAvant;
    [UnityEngine.Range(-3f, 3f)] public float intensiteB; float intensiteBAvant;
    [UnityEngine.Range(0f, 1f)] public float debutIntensiteB; float debutIntensiteBAvant;


    void Awake()
    {
    }
    
    void Start()
    {
        cheminTable111 = System.IO.Path.Combine(cheminEcriture, "Table111.bin");
        cheminTable222 = System.IO.Path.Combine(cheminEcriture, "Table222.bin");
        cheminProgression222 = System.IO.Path.Combine(cheminEcriture, "AvancementCreationTable222.txt");

        dicoFaces.Add(lCouleurs[Front], Front);
        dicoFaces.Add(lCouleurs[Back], Back);
        dicoFaces.Add(lCouleurs[Right], Right);
        dicoFaces.Add(lCouleurs[Left], Left);
        dicoFaces.Add(lCouleurs[Up], Up);
        dicoFaces.Add(lCouleurs[Down], Down);

        MAJLangueSysteme();
        
        InitialiserCreateurCubies();
        cube = new GameObject("RubiksCube");
        cube.transform.SetParent(transform);
        cube.transform.localRotation = Quaternion.identity;
        CreerCube();
        AfficherLogos();

        FieldInfo[] lVariablesSlider = GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        foreach (FieldInfo variable in lVariablesSlider)
        {
            RangeAttribute range = variable.GetCustomAttribute<RangeAttribute>();
            if (range != null)
                dicoVariables.Add(variable.Name, variable.GetValue(this));
        }
    }

    void Update()
    {
        CreerLangueSysteme();
        CreerCubies();
        CreerCube();
        CreerPatron(false);
        ColorierCube(false, cubeCubies, dimensionCube);
        CreerDrag();
        CreerMouvements();
        AfficherLogos();
    }

    void OnApplicationQuit()
    {
        FieldInfo[] lVariablesSlider = GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        List<string> lTextesVariables = new();
        foreach (FieldInfo variable in lVariablesSlider)
        {
            RangeAttribute range = variable.GetCustomAttribute<RangeAttribute>();
            if (range != null && !Equals(dicoVariables[variable.Name], variable.GetValue(this)))
                lTextesVariables.Add($"{variable.Name} = {variable.GetValue(this)} (min={range.min}, max={range.max})");
        }
        Debug.Log($"VARIABLES A CHANGER : \n{string.Join('\n', lTextesVariables)}");
    }
}





/* A FAIRE 
 * Kisbort hashing
 * meilleures h(n)
 * meilleur fonction de mouvement
 * meilleur optimisation du chemin (pas stocker tout le chemin)
 * ...
 * vitesse mouvements pas linéaire
 */

/* A FAIRE SI L'ENVIE (<=> moins important || trop chiant)
 * OLL / PLL complet pour 3x3x3 (inutile mais plus rapide)
 * table pour le 2x2x2 -> O(11)
 * ne pas être dépendant de la face blanche
 */

/* COMPARITIF SCRAMBLE
indexation 2D/3D/4D -> 1D :
    - 808ms / 2x2x2 -> 343ms / 2x2x2
    - 25 mouv mélange 3x3x3 en 2.3"  -> 2.3"
    - 60 mouv mélange 5x5x5 en 5" -> 5.3"    
    - 160 mouv mélange 10x10x10 en 25" -> 24.5"
    - 260 mouv mélange 15x15x15 en 1'36 -> 
    - 360 mouv mélange 20x20x20 en 7'23 ->  

Fin :
    - dimension 1 : 5ms 452µs / scramble de 3 mouvements (total : 1,003s)
    - dimension 2 : 13ms 970µs / scramble de 11 mouvements (total : 1,006s)
    - dimension 3 : 31ms 778µs / scramble de 25 mouvements (total : 1,017s)
    - dimension 4 : 60ms 918µs / scramble de 40 mouvements (total : 1,036s)
    - dimension 5 : 96ms 994µs / scramble de 60 mouvements (total : 1,067s)
    - dimension 6 : 151ms 317µs / scramble de 80 mouvements (total : 1,059s)
    - dimension 7 : 183ms 959µs / scramble de 100 mouvements (total : 1,104s)
    - dimension 8 : 263ms 971µs / scramble de 120 mouvements (total : 1,32s)
    - dimension 9 : 289ms 566µs / scramble de 140 mouvements (total : 1,158s)
    - dimension 10 : 396ms 886µs / scramble de 160 mouvements (total : 1,191s)
    - dimension 11 : 473ms 932µs / scramble de 180 mouvements (total : 1,422s)
    - dimension 12 : 537ms 375µs / scramble de 200 mouvements (total : 1,612s)
    - dimension 13 : 527ms 530µs / scramble de 220 mouvements (total : 1,055s)
    - dimension 14 : 685ms 852µs / scramble de 240 mouvements (total : 1,372s)
    - dimension 15 : 1s 171ms / scramble de 260 mouvements (total : 2,344s)
    - dimension 16 : 1s 352ms / scramble de 280 mouvements (total : 2,704s)
    - dimension 17 : 1s 73ms / scramble de 300 mouvements (total : 2,146s)
    - dimension 18 : 1s 279ms / scramble de 320 mouvements (total : 2,56s)
    - dimension 19 : 1s 530ms / scramble de 340 mouvements (total : 3,06s)
    - dimension 20 : 1s 784ms / scramble de 360 mouvements (total : 3,569s)
 */

/* ECHANTILLON DU TEMPS DE TRAVAIL
 * 24/07 : ~4h
 * 25/07 : >3h
 * 26/07 : ~3h45
 * 27/07 : ~5h10
 * 28/07 : ~2h30-3h
 * 29/07 : ~1h
 * 30/07 : 4h50
 * 31/07 : ???
 * 01/08 : >3h
 * 02/08
 * 21/08 : 5-8h
 */