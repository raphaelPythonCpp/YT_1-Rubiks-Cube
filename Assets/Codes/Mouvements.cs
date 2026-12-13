using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class RubiksCubeHolder
{
    List<(int nbCouches, int coucheDepart, int lettre)> lMouvementsAutorises = new();
    List<(string nomBloc, int typeBloc, int nbMouvementsTotal, List<(int nbCouches, int coucheDepart, int lettre)> lMouvements)> lMouvementsAFaire2D = new();
    bool mouvementEnCours = false, attenteMouvementEnCours = false, pauseEnCours = false;
    int iMouvementEnCours = -1, iMouvementEnCoursTotal = -1, blocInput = 0, blocMelange = 1, blocSolve = 2;
    readonly Dictionary<Key, int> lTouchesMouvements = new()
    {
        { Key.F, F }, { Key.B, B }, { Key.R, R }, { Key.L, L }, { Key.U, U }, { Key.D, D },
        { Key.X, X }, { Key.Y, Y }, { Key.Z, Z },
        { Key.M, M }, { Key.E, E }, { Key.S, S },
        { Key.UpArrow, X }, { Key.DownArrow, X_ }, { Key.LeftArrow, Y }, { Key.RightArrow, Y_ }
    };
    readonly Key[] tTouchesChiffres = { Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9 };
    enum Rotations { X90, X_90, X180, Y90, Y_90, Y180, Z90, Z_90, Z180 };
    static Vector3Int NouvellePosition(Rotations rotation, int x, int y, int z, int n)
    {
        return rotation switch
        {
            Rotations.X90 => new(x, n - 1 - z, y),
            Rotations.X_90 => new(x, z, n - 1 - y),
            Rotations.X180 => new(x, n - 1 - y, n - 1 - z),

            Rotations.Y90 => new(z, y, n - 1 - x),
            Rotations.Y_90 => new(n - 1 - z, y, x),
            Rotations.Y180 => new(n - 1 - x, y, n - 1 - z),

            Rotations.Z90 => new(n - 1 - y, x, z),
            Rotations.Z_90 => new(y, n - 1 - x, z),
            Rotations.Z180 => new(n - 1 - x, n - 1 - y, z),

            _ => throw new ArgumentOutOfRangeException()
        };
    }

    static int[] ChangementFaces(Rotations rotation)
    {
        return rotation switch
        {
            Rotations.X90 => new int[6] { Up, Down, Right, Left, Back, Front },
            Rotations.X_90 => new int[6] { Down, Up, Right, Left, Front, Back },
            Rotations.X180 => new int[6] { Back, Front, Right, Left, Down, Up },

            Rotations.Y90 => new int[6] { Left, Right, Front, Back, Up, Down },
            Rotations.Y_90 => new int[6] { Right, Left, Back, Front, Up, Down },
            Rotations.Y180 => new int[6] { Back, Front, Left, Right, Up, Down },

            Rotations.Z90 => new int[6] { Front, Back, Up, Down, Left, Right },
            Rotations.Z_90 => new int[6] { Front, Back, Down, Up, Right, Left },
            Rotations.Z180 => new int[6] { Front, Back, Left, Right, Down, Up },

            _ => throw new ArgumentOutOfRangeException()
        };
    }
    static Vector3 RotationUnity(Rotations rotation)
    {
        return rotation switch
        {
            Rotations.X90 => new Vector3(90, 0, 0),
            Rotations.X_90 => new Vector3(-90, 0, 0),
            Rotations.X180 => new Vector3(180, 0, 0),

            Rotations.Y90 => new Vector3(0, 90, 0),
            Rotations.Y_90 => new Vector3(0, -90, 0),
            Rotations.Y180 => new Vector3(0, 180, 0),

            Rotations.Z90 => new Vector3(0, 0, 90),
            Rotations.Z_90 => new Vector3(0, 0, -90),
            Rotations.Z180 => new Vector3(0, 0, 180),

            _ => throw new ArgumentOutOfRangeException()
        };
    }
    static int Axe(Rotations rotation)
    {
        return rotation switch
        {
            Rotations.X90 => X,
            Rotations.X_90 => X,
            Rotations.X180 => X,

            Rotations.Y90 => Y,
            Rotations.Y_90 => Y,
            Rotations.Y180 => Y,

            Rotations.Z90 => Z,
            Rotations.Z_90 => Z,
            Rotations.Z180 => Z,

            _ => throw new ArgumentOutOfRangeException()
        };
    }
    readonly (int face, int mouvementOppose, int mouvementHalf, Rotations typeRotation)[] lMouvements =
    {
        /*F*/ (Front, F_,  F2, Rotations.Z_90),  /*F_*/ (Front, F,  F2,   Rotations.Z90),  /*F2*/ (Front, F2,  F2,  Rotations.Z180),
        /*B*/ (Back,  B_,  B2,  Rotations.Z90),  /*B_*/ (Back,  B,  B2,   Rotations.Z_90), /*B2*/ (Back,  B2,  B2,  Rotations.Z180),
        /*R*/ (Right, R_,  R2,  Rotations.X90),  /*R_*/ (Right, R,  R2,   Rotations.X_90), /*R2*/ (Right, R2,  R2,  Rotations.X180),
        /*L*/ (Left,  L_,  L2,  Rotations.X_90), /*L_*/ (Left,  L,  L2,   Rotations.X90),  /*L2*/ (Left,  L2,  L2,  Rotations.X180),
        /*U*/ (Up,    U_,  U2,  Rotations.Y90),  /*U_*/ (Up,    U,  U2,   Rotations.Y_90), /*U2*/ (Up,    U2,  U2,  Rotations.Y180),
        /*D*/ (Down,  D_,  D2,  Rotations.Y_90), /*D_*/ (Down,  D,  D2,   Rotations.Y90),  /*D2*/ (Down,  D2,  D2,  Rotations.Y180),
        /*X*/ (Right, X_,  X2,  Rotations.X90),  /*X_*/ (Right, X,  X2,   Rotations.X_90), /*X2*/ (Right, X2,  X2,  Rotations.X180),
        /*Y*/ (Up,    Y_,  Y2,  Rotations.Y90),  /*Y_*/ (Up,    Y,  Y2,   Rotations.Y_90), /*Y2*/ (Up,    Y2,  Y2,  Rotations.Y180),
        /*Z*/ (Front, Z_,  Z2,  Rotations.Z_90), /*Z_*/ (Front, Z,  Z2,   Rotations.Z90),  /*Z2*/ (Front, Z2,  Z2,  Rotations.Z180),
        /*M*/ (Right, M_,  M2,  Rotations.X90),  /*M_*/ (Right, M,  M2,   Rotations.X_90), /*M2*/ (Right, M2,  M2,  Rotations.X180),
        /*E*/ (Up,    E_,  E2,  Rotations.Y90),  /*E_*/ (Up,    E,  E2,   Rotations.Y_90), /*E2*/ (Up,    E2,  E2,  Rotations.Y180),
        /*S*/ (Front, S_,  S2,  Rotations.Z_90), /*S_*/ (Front, S,  S2,   Rotations.Z90),  /*S2*/ (Front, S2,  S2,  Rotations.Z180),
    };
    readonly (char lettre, char ajout)[] lMouvementsString =
    {
        ('F', ' '), ('F', '\''), ('F', '2'),
        ('B', ' '), ('B', '\''), ('B', '2'),
        ('R', ' '), ('R', '\''), ('R', '2'),
        ('L', ' '), ('L', '\''), ('L', '2'),
        ('U', ' '), ('U', '\''), ('U', '2'),
        ('D', ' '), ('D', '\''), ('D', '2'),
        ('X', ' '), ('X', '\''), ('X', '2'),
        ('Y', ' '), ('Y', '\''), ('Y', '2'),
        ('Z', ' '), ('Z', '\''), ('Z', '2'),
        ('M', ' '), ('M', '\''), ('M', '2'),
        ('E', ' '), ('E', '\''), ('E', '2'),
        ('S', ' '), ('S', '\''), ('S', '2')
    };

    void CreerMouvements()
    {
        TesterClavierMouvements();
	    if (!mouvementEnCours && !attenteMouvementEnCours && lMouvementsAFaire2D.Count > 0)
            LancerProchainMouvement();
        if (mouvementEnCours && !pauseEnCours)
            FaireMouvementInterpolation();
        if (attenteMouvementEnCours)
        {
            if (deltaTempsMouvementsActuelle >= deltaTempsMouvements)
                attenteMouvementEnCours = false;
            deltaTempsMouvementsActuelle += Time.deltaTime;
        }
    }

    void TesterClavierMouvements()
    {
        bool prime = Keyboard.current.leftShiftKey.isPressed;
        bool half = Keyboard.current.rightShiftKey.isPressed;
        for (int i = 0; i <= 9; i++)
        {
            if (Keyboard.current[tTouchesChiffres[i]].wasPressedThisFrame)
            {
                coucheProchainMouvement = coucheProchainMouvement * 10 + i;
            }
        }
        if (Keyboard.current.backspaceKey.wasPressedThisFrame)
            coucheProchainMouvement /= 10;
        foreach (Key touche in lTouchesMouvements.Keys)
        {
            if (Keyboard.current[touche].wasPressedThisFrame)
            {
                int lettre = lTouchesMouvements[touche] + (half ? 2 : (prime ? 1 : 0));
                if (lettre < X) //F - > D2
                {
                    int coucheBornee = Math.Max(1, Math.Min(coucheProchainMouvement, dimensionCube / 2));
                    lMouvementsAFaire2D.Add(("", blocInput, 1, new List<(int, int, int)> { (coucheBornee, 0, lettre) }));
                }
                else if (lettre < M) //X -> Z2
                {
                    lMouvementsAFaire2D.Add(("", blocInput, 1, new List<(int, int, int)> { (dimensionCube, 0, lettre) }));
                }
                else //M -> S2
                {
                    int coucheBornee = (dimensionCube % 2 == 0 ? Math.Max(2, Math.Min(dimensionCube - 2, coucheProchainMouvement - coucheProchainMouvement % 2)) : Math.Max(1, Math.Min(dimensionCube - 1, coucheProchainMouvement - (1 - coucheProchainMouvement % 2))));
                    int coucheDepart = dimensionCube / 2 - coucheBornee / 2;
                    lMouvementsAFaire2D.Add(("", blocInput, 1, new List<(int, int, int)> { (coucheBornee, coucheDepart, lettre) }));
                }

                coucheProchainMouvement = 0;
            }
        }
        MAJTexteProchainMouvement(fin: $"({coucheProchainMouvement})--{Math.Max(1, Math.Min(coucheProchainMouvement, dimensionCube / 2))}?w{(prime ? "'" : "")}");
    }

    void FaireMouvementInterpolation(bool finForcee=false)
    {
        bool changement = false;
        foreach (Cubie cubie in cubeCubies)
        {
            if (cubie == null || !cubie.bouge)
                continue;
            if (vitesseMouvements == vitesseMouvementsMax || finForcee)
            {
                cubie.cubie.transform.localRotation = cubie.rotationTarget;
                cubie.cubie.transform.localPosition = cubie.positionTarget;
                //continue;
            }
            else if (cubie.angleTotal == -1f)
            {
                cubie.cubie.transform.localRotation = Quaternion.RotateTowards(cubie.cubie.transform.localRotation, cubie.rotationTarget, vitesseMouvements * Math.Min(Time.deltaTime, 0.1f) * cubie.facteurRotation);
                Quaternion deltaApplique = cubie.cubie.transform.localRotation * Quaternion.Inverse(cubie.rotationDepart);
                cubie.cubie.transform.localPosition = deltaApplique * cubie.positionDepart;
            }
            else
            {
                cubie.angleParcouru = Mathf.Min(cubie.angleParcouru + vitesseMouvements * Math.Min(Time.deltaTime, 0.1f) * cubie.facteurRotation, cubie.angleTotal);
                Quaternion delta = Quaternion.AngleAxis(cubie.angleParcouru, cubie.axeRotation);
                cubie.cubie.transform.localRotation = delta * cubie.rotationDepart;
                cubie.cubie.transform.localPosition = delta * cubie.positionDepart;
            }

            if (Quaternion.Angle(cubie.cubie.transform.localRotation, cubie.rotationTarget) > 1f)
                changement = true;
            else
            {
                cubie.cubie.transform.localRotation = cubie.rotationTarget;
                cubie.cubie.transform.localPosition = cubie.positionTarget;
            }
        }

        if (!changement)
        {
            foreach (Cubie cubie in cubeCubies)
            {
                if (cubie == null)
                    continue;
                cubie.bouge = false;
            }
            if (lMouvementsAFaire2D.Count > 0 && iMouvementEnCours >= lMouvementsAFaire2D[0].lMouvements.Count)
            {
                if (lMouvementsAFaire2D[0].typeBloc == blocMelange)
                    MAJTexteMelange();
                else if (lMouvementsAFaire2D[0].typeBloc == blocSolve)
                    MAJTexteSolve();
                iMouvementEnCours = -1;
                if (iMouvementEnCoursTotal >= lMouvementsAFaire2D[0].nbMouvementsTotal)
                    iMouvementEnCoursTotal = -1;
                lMouvementsAFaire2D.RemoveAt(0);
                MAJTexteBloc();

            }
            mouvementEnCours = false;
            attenteMouvementEnCours = true;
            deltaTempsMouvementsActuelle = 0f;
        }
    }

    void LancerProchainMouvement(bool finForcee = false)
    {
        while (lMouvementsAFaire2D[0].lMouvements.Count == 0)
        {
            lMouvementsAFaire2D.RemoveAt(0);
            if (lMouvementsAFaire2D.Count == 0)
                return;
        }

        bool glitchMouvements = (nbMouvementsParFrame == nbMouvementsParFrameMax);

        iMouvementEnCours = Math.Max(0, iMouvementEnCours);
        iMouvementEnCoursTotal = Math.Max(0, iMouvementEnCoursTotal);
        (int iG, int iD) = (glitchMouvements||finForcee ? (iMouvementEnCours, lMouvementsAFaire2D[0].lMouvements.Count) : (iMouvementEnCours, Math.Min(lMouvementsAFaire2D[0].lMouvements.Count, iMouvementEnCours + nbMouvementsParFrame))); //[iG ; iD[

        foreach (Cubie cubie in cubeCubies)
        {
            if (cubie == null)
                continue;
            cubie.rotationDepart = cubie.cubie.transform.localRotation;
            cubie.rotationTarget = cubie.rotationDepart;
            cubie.positionDepart = cubie.cubie.transform.localPosition;
            cubie.positionTarget = cubie.positionDepart;
        }

        if (finForcee || nbMouvementsParFrame > 1)
        {
            foreach (Cubie cubie in cubeCubies)
            {
                if (cubie == null)
                    continue;
                cubie.angleTotal = -1f;
            }
            MAJTexteProchainsMouvements(debut: texteProchainsMouvements.transform.GetComponent<TextMeshProUGUI>().text.Split(':')[0].Trim(), fin:"(plenty)");
        }
        else
        {
            Vector3 rotation = RotationUnity(lMouvements[lMouvementsAFaire2D[0].lMouvements[iG].lettre].typeRotation);
            float angleTotal = rotation.magnitude;
            Vector3 axeRotation = rotation.normalized;  // (±1,0,0), (0,±1,0) ou (0,0,±1)
            foreach (Cubie cubie in cubeCubies)
            {
                if (cubie == null)
                    continue;
                cubie.angleTotal = angleTotal;
                cubie.angleParcouru = 0f;
                cubie.axeRotation = axeRotation;
            }
            MAJTexteProchainsMouvements(debut: texteProchainsMouvements.transform.GetComponent<TextMeshProUGUI>().text.Split(':')[0].Trim(), fin: string.Join(" ", lMouvementsAFaire2D[0].lMouvements.GetRange(iD-1, Math.Min(lMouvementsAFaire2D[0].lMouvements.Count-(iD-1), 3)).Select(x => MouvementString(x.Item1, x.Item2, x.Item3)))); 
        }
        for (int i=iG; i<iD; i++)
        {
            (int nbCouches, int coucheDepart, int lettre) = lMouvementsAFaire2D[0].lMouvements[i];
            MAJMouvement(nbCouches, coucheDepart, lettre, lancerMouvement:true); //pour rotationTarget et nouveau (x, y, z)
        }
        MAJCube(position: true, taille: false, rotation: false, lancerMouvement:true); //pour positionTarget
        MAJPatron(taille: false, position: false, rotation: false, couleur: true);

        float rotationMax = 0f;
        foreach (Cubie cubie in cubeCubies)
        {
            if (cubie == null)
                continue;
            rotationMax = Mathf.Max(rotationMax, Quaternion.Angle(cubie.rotationDepart, cubie.rotationTarget));
        }
        foreach (Cubie cubie in cubeCubies)
        {
            if (cubie == null)
                continue;
            cubie.facteurRotation = Quaternion.Angle(cubie.rotationDepart, cubie.rotationTarget) / rotationMax;
            cubie.bouge = (cubie.facteurRotation > 0f);
        }

        iMouvementEnCours += iD - iG;
        iMouvementEnCoursTotal += iD - iG;
        int typeBloc = lMouvementsAFaire2D[0].typeBloc;
        int nbMouvementsTotal = lMouvementsAFaire2D[0].nbMouvementsTotal;
        if (typeBloc == blocMelange)
        {
            string debut = (langueSysteme == Langues.Francais ? "Melange en cours..." : (langueSysteme == Langues.Anglais ? "Scrambling..." : (langueSysteme == Langues.Chinois ? "打乱..." : "XXX")));
            string fin = $"({Math.Round(100 * iMouvementEnCoursTotal / (float)nbMouvementsTotal, 2):00.00}%)";
            MAJTexteMelange(debut: debut, fin: fin);
        }
        else if (typeBloc == blocSolve)
        {
            string debut = (langueSysteme == Langues.Francais ? "Resolution en cours..." : (langueSysteme == Langues.Anglais ? "Solving..." : (langueSysteme == Langues.Chinois ? "还原魔方..." : "XXX")));
            string fin = $"({Math.Round(100 * iMouvementEnCoursTotal / (float)nbMouvementsTotal, 2):00.00}%)";
            MAJTexteSolve(debut: debut, fin: fin);
        }
        MAJTexteBloc(typeBloc: typeBloc, nomBloc: lMouvementsAFaire2D[0].nomBloc, iMouvement: iMouvementEnCours, nbMouvements: lMouvementsAFaire2D[0].lMouvements.Count);
        mouvementEnCours = true;
    }

    void MAJMouvement(int nbCouches, int coucheDepart, int lettre, bool lancerMouvement)
    {
        if (nbCouches == -1)
        {
            if (lettre == X) //axe
                cube.transform.localRotation = Quaternion.Euler(coucheDepart, yOrientationCube, zOrientationCube);
            else if (lettre == Y)
                cube.transform.localRotation = Quaternion.Euler(xOrientationCube, coucheDepart, zOrientationCube);
            else if (lettre == Z)
                cube.transform.localRotation = Quaternion.Euler(xOrientationCube, yOrientationCube, coucheDepart);
            else
                Debug.LogError($"Wtf le mouvement fantome est invalide : nbCouches {nbCouches} coucheDepart {coucheDepart} lettre {lettre}");
            return;
        }

        int face = lMouvements[lettre].face;
        Vector3Int positionFace = lFacesPatron[face].positionFace * (dimensionCube - 1);
        Vector3Int direction1Face = lFacesPatron[face].direction1Face;
        Vector3Int direction2Face = lFacesPatron[face].direction2Face;
        Vector3Int direction3Face = lFacesPatron[face].direction3Face;
        List<Cubie[]> lMatricesFaces = CubiesDansFace(face, nbCouches, coucheDepart);
        int ix = dimensionCube * dimensionCube, iy = dimensionCube;

        void MAJ(int k, int j, int i)
        {
            Vector3Int positionCubie = positionFace + (i+coucheDepart) * direction1Face + j * direction2Face + k * direction3Face;
            Vector3Int nouvellePositionCubie = NouvellePosition(lMouvements[lettre].typeRotation, positionCubie.x, positionCubie.y, positionCubie.z, dimensionCube);
            Cubie cubie = lMatricesFaces[i][k * iy + j];
            if (lancerMouvement)
                cubie.rotationTarget = Quaternion.Euler(RotationUnity(lMouvements[lettre].typeRotation)) * cubie.rotationTarget;
            else
                cubie.cubie.transform.localRotation = Quaternion.Euler(RotationUnity(lMouvements[lettre].typeRotation)) * cubie.cubie.transform.localRotation;
            MAJStickers(ChangementFaces(lMouvements[lettre].typeRotation), cubie);
            cubeCubies[nouvellePositionCubie.x * ix + nouvellePositionCubie.y * iy + nouvellePositionCubie.z] = cubie;
        }
        
        for (int i = 0; i < nbCouches; i++)
        {
            bool facePleine = (i + coucheDepart == 0 || i + coucheDepart == dimensionCube - 1);
            for (int j = 0; j < dimensionCube; j++)
            {
                if (dimensionCube <= dimensionMaxCubeComplet || facePleine)
                {
                    for (int k = 0; k < dimensionCube; k++)
                    {
                        MAJ(k, j, i);
                    }
                }
                else if (j < dimensionCube - 1)
                {
                    MAJ(0, dimensionCube - 1 - j, i);
                    MAJ(dimensionCube - 1 - j, dimensionCube - 1, i);
                    MAJ(dimensionCube - 1, j, i);
                    MAJ(j, 0, i);
                }
            }
        }
    }

    void MAJStickers(int[] lChangements, Cubie cubie)
    {
        int[] lNouveauxStickers = new int[6];
        GameObject[] lNouveauxStickersGO = new GameObject[6];
        for (int i = 0; i < 6; i++)
        {
            lNouveauxStickers[lChangements[i]] = cubie.lStickers[i];
            lNouveauxStickersGO[lChangements[i]] = cubie.lStickersGO[i];
        }
        cubie.lStickers = lNouveauxStickers;
        cubie.lStickersGO = lNouveauxStickersGO;
    }

    void CreerMouvementsAutorises()
    {
        lMouvementsAutorises.Clear();
        lMouvementsAutorises = MouvementsAutorises(dimensionCube);
    }
    List<(int, int, int)> MouvementsAutorises(int dimension)
    {
        List<(int, int, int)> lNouveauxMouvementsAutorises = new();
        int coucheMax = dimension / 2;
        for (int lettre = F; lettre <= D2; lettre++)
        {
            for (int nbCouches = 1; nbCouches <= coucheMax; nbCouches++)
            {
                lNouveauxMouvementsAutorises.Add((nbCouches, 0, lettre));
            }
        }
        for (int lettre = X; lettre <= Z2; lettre++)
        {
            lNouveauxMouvementsAutorises.Add((dimension, 0, lettre));
        }
        for (int lettre = M; lettre <= S2; lettre++)
        {
            for (int nbCouches = 1; nbCouches <= dimension - 2; nbCouches += 2)
            {
                lNouveauxMouvementsAutorises.Add((nbCouches, dimension / 2 - nbCouches / 2, lettre));
            }
        }

        return lNouveauxMouvementsAutorises;
    }

    string MouvementString(int nbCouches, int coucheDepart, int lettre){
        string partieNbCouches = ((X <= lettre && lettre <= Z2) || nbCouches <= 2 ? "" : $"{nbCouches}"); //lenMax = 2
        string partieLettre = (nbCouches == 1 ? $"{lMouvementsString[lettre].lettre}{lMouvementsString[lettre].ajout}" : $"{lMouvementsString[lettre].lettre}w{lMouvementsString[lettre].ajout}"); //lenMax = 3
        string partieCoucheDepart = (coucheDepart == 0 ? "" : $"^{coucheDepart}"); //lenMax = 3
        string mouvement = partieNbCouches + partieLettre + partieCoucheDepart;
        return mouvement.PadLeft(4+mouvement.Length/2).PadRight(8);
    }
    public List<Cubie[]> CubiesDansFace(int face, int nbCouches, int coucheDepart)
    {
        Vector3Int positionFace = lFacesPatron[face].positionFace * (dimensionCube - 1);
        Vector3Int direction1Face = lFacesPatron[face].direction1Face;
        Vector3Int direction2Face = lFacesPatron[face].direction2Face;
        Vector3Int direction3Face = lFacesPatron[face].direction3Face;

        List<Cubie[]> lMatricesFaces = new();
        int ix = dimensionCube * dimensionCube, iy = dimensionCube;
        for (int i = coucheDepart; i < coucheDepart + nbCouches; i++)
        {
            bool facePleine = (i + coucheDepart == 0 || i + coucheDepart == dimensionCube - 1);
            Cubie[] matriceFace = new Cubie[dimensionCube * dimensionCube];
            for (int j = 0; j < dimensionCube; j++)
            {
                if (dimensionCube <= dimensionMaxCubeComplet || facePleine)
                {
                    for (int k = 0; k < dimensionCube; k++)
                    {
                        Vector3Int positionCubie = positionFace + i * direction1Face + j * direction2Face + k * direction3Face;
                        matriceFace[k * iy + j] = cubeCubies[positionCubie.x * ix + positionCubie.y * iy + positionCubie.z];
                    }
                }
                else if (j < dimensionCube - 1)
                {
                    Vector3Int positionCubie = positionFace + i * direction1Face + (dimensionCube-1-j) * direction2Face;
                    matriceFace[dimensionCube-1-j] = cubeCubies[positionCubie.x * ix + positionCubie.y * iy + positionCubie.z];
                    positionCubie = positionFace + i * direction1Face + (dimensionCube-1) * direction2Face + (dimensionCube-1-j) * direction3Face;
                    matriceFace[(dimensionCube-1-j) * iy + dimensionCube-1] = cubeCubies[positionCubie.x * ix + positionCubie.y * iy + positionCubie.z];
                    positionCubie = positionFace + i * direction1Face + j * direction2Face + (dimensionCube - 1) * direction3Face;
                    matriceFace[(dimensionCube-1) * iy + j] = cubeCubies[positionCubie.x * ix + positionCubie.y * iy + positionCubie.z];
                    positionCubie = positionFace + i * direction1Face + j * direction3Face;
                    matriceFace[j * iy] = cubeCubies[positionCubie.x * ix + positionCubie.y * iy + positionCubie.z]; 
                }
            }
            lMatricesFaces.Add(matriceFace);
        }

        return lMatricesFaces;
    }

    List<(int, int, int)> FiltrageMouvements(List<(int, int, int)> lMouvementsAFiltrer)
    {
        int iM = 0;
        while (lMouvementsAFiltrer.Count > 1 && iM+1 < lMouvementsAFiltrer.Count)
        {
            (int nbCouches1, int coucheDepart1, int lettre1) = lMouvementsAFiltrer[iM];
            (int nbCouches2, int coucheDepart2, int lettre2) = lMouvementsAFiltrer[iM+1];
            if (lMouvements[lettre1].face == lMouvements[lettre2].face && nbCouches1 == nbCouches2 && coucheDepart1 == coucheDepart2)
            {
                if (lettre1 == lMouvements[lettre2].mouvementOppose)
                {
                    lMouvementsAFiltrer.RemoveAt(iM);
                    lMouvementsAFiltrer.RemoveAt(iM);
                    iM = Math.Max(0, iM-1);
                }
                else if (lettre1 == lettre2)
                {
                    lMouvementsAFiltrer[iM] = (nbCouches1, coucheDepart1, lMouvements[lettre1].mouvementHalf);
                    lMouvementsAFiltrer.RemoveAt(iM+1);
                }
                else //un Half & un Quarter
                {
                    int mouvementModifie = -1;
                    if (lettre1 == lMouvements[lettre2].mouvementHalf) //lettre 2 est Quarter
                        mouvementModifie = lMouvements[lettre2].mouvementOppose;
                    else
                        mouvementModifie = lMouvements[lettre1].mouvementOppose;
                    lMouvementsAFiltrer[iM] = (nbCouches1, coucheDepart1, mouvementModifie);
                    lMouvementsAFiltrer.RemoveAt(iM+1);
                }
            }
            else
            {
                iM++;
            }           
        }
        return lMouvementsAFiltrer;
    }

    public void PausePlay()
    {
        pauseEnCours = !pauseEnCours;
        if (pauseEnCours)
        {
            boutonPause.SetActive(false);
            boutonPlay.SetActive(true);
        }
        else
        {
            boutonPause.SetActive(true);
            boutonPlay.SetActive(false);
        }
    }

    public void Avancer()
    {
        int nbBlocsAvant = lMouvementsAFaire2D.Count;
        if (nbBlocsAvant == 0)
            return;
        FaireMouvementInterpolation(finForcee: true);
        if (lMouvementsAFaire2D.Count == nbBlocsAvant)
        {
            LancerProchainMouvement(finForcee: true);
            FaireMouvementInterpolation(finForcee: true);
        }
    }

    public void Finir()
    {
        while (lMouvementsAFaire2D.Count > 0)
        {
            Avancer();
        }
    }

    [ContextMenu("TestRapidite")]
    void TestRapidite()
    {
        List<(int, int, int)> lMouvements = new();
        for (int i=0; i<50; i++)
        {
            for (int lettre=X; lettre<=Z2; lettre++)
            {
                lMouvements.Add((dimensionCube, 0, lettre));
            }
        }
        lMouvementsAFaire2D.Add(("Test", blocMelange, lMouvements.Count, lMouvements));
    }
};