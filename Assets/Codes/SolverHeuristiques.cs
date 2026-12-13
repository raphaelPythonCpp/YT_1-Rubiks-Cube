using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class RubiksCubeHolder
{
    int HeuristiqueCube(int[] cube, int dimension)
    {
        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;
        int score = 0;
        for (int x = 0; x < dimension; x++)
        {
            for (int y = 0; y < dimension; y++)
            {
                for (int z = 0; z < dimension; z++)
                {
                    for (int f = 0; f < 6; f++)
                    {
                        int couleurAttendue = (lConditionsStickers[f](x, y, z, dimension) ? f : -1);
                        score += (cube[x * ix + y * iy + z * iz + f] == couleurAttendue ? 0 : 1);
                    }
                }
            }
        }
        return score;
    }
    int HeuristiqueCentre(int[] cube, int dimension, int couleurHeuristique, int face = -1)
    {
        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;
        int scoreMin = int.MaxValue;
        int[] lFaces = (face == -1 ? new int[6] { Front, Back, Right, Left, Up, Down } : new int[1] { face });
        foreach (int f in lFaces)
        {
            Vector3Int positionFace = lFacesPatron[f].positionFace * (dimension - 1);
            Vector3Int direction2 = lFacesPatron[f].direction2Face;
            Vector3Int direction3 = lFacesPatron[f].direction3Face;

            int score = 0;
            for (int j = 0; j < dimension; j++)
            {
                for (int k = 0; k < dimension; k++)
                {
                    bool estAreteOuCoin = (j == 0 || k == 0 || j == dimension - 1 || k == dimension - 1);
                    if (estAreteOuCoin)
                        continue;
                    Vector3Int position = positionFace + j * direction2 + k * direction3;
                    score += (cube[position.x * ix + position.y * iy + position.z * iz + f] == couleurHeuristique ? 0 : 1);
                }
            }
            scoreMin = (score < scoreMin ? score : scoreMin);
        }
        return scoreMin;
    }

    int HeuristiqueCentreBlancEnBas(int[] cube, int dimension)
    {
        return HeuristiqueCentre(cube, dimension, CouleurDown, Down);
    }

    int HeuristiqueCentres(int[] cube, int dimension)
    {
        int sommeScores = 0;
        for (int face=0; face<6; face++)
        {
            sommeScores += HeuristiqueCentre(cube, dimension, face);
        }
        return sommeScores;
    }

    int HeuristiqueCentreSpeciaux(int[] cube, int dimension, Color[] lCouleursCentres)
    {
        int sommeScore = 0;
        foreach (Color couleurCentre in lCouleursCentres)
        {
            sommeScore += HeuristiqueCentre(cube, dimension, dicoFaces[couleurCentre]);
        }
        return sommeScore;
    }

    int HeuristiqueAretes(int[] cube, int dimension, int[] lIAretes = null)
    {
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
        lIAretes = (lIAretes == null ? new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 } : lIAretes);

        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;
        int score = 0;
        foreach (int iArete in lIAretes)
        {
            (Vector3Int positionArete, Vector3Int directionArete, int face1, int face2) = lAretes[iArete];
            Vector3Int positionAvant = positionArete + 1 * directionArete;
            for (int i=2; i<dimension-1; i++)
            {
                Vector3Int position = positionArete + i * directionArete;
                score += (cube[positionAvant.x * ix + positionAvant.y * iy + positionAvant.z * iz + face1] == cube[position.x*ix + position.y*iy + position.z*iz + face1] && cube[positionAvant.x * ix + positionAvant.y * iy + positionAvant.z * iz + face2] == cube[position.x*ix + position.y*iy + position.z*iz + face2] ? 0 : 1);
                positionAvant = position;
            }
        }
        return score;
    }


    int HeuristiqueFace(int[] cube, int dimension, int couleurHeuristique, int face = -1)
    {
        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;
        int scoreMin = int.MaxValue;
        int[] lFaces = (face == -1 ? new int[6] { Front, Back, Right, Left, Up, Down } : new int[1] { face });
        foreach (int f in lFaces)
        {
            Vector3Int positionFace = lFacesPatron[f].positionFace * (dimension - 1);
            Vector3Int direction2 = lFacesPatron[f].direction2Face;
            Vector3Int direction3 = lFacesPatron[f].direction3Face;

            int score = 0;
            for (int i = 0; i < dimension; i++)
            {
                for (int j = 0; j < dimension; j++)
                {
                    Vector3Int position = positionFace + i * direction2 + j * direction3;
                    score += (cube[position.x * ix + position.y * iy + position.z * iz + f] == couleurHeuristique ? 0 : 1);
                }
            }
            scoreMin = (score < scoreMin ? score : scoreMin);
        }
        return scoreMin;
    }

    int HeuristiqueFaceEnBas(int[] cube, int dimension)
    {
        return HeuristiqueFace(cube, dimension, CouleurDown, Down);
    }

    int HeuristiqueCouronne(int[] cube, int dimension, int couleurCouronne, int face = -1)
    {
        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;
        int[] matriceFace = new int[dimension * dimension * 6];
        int scoreMin = int.MaxValue, scoreMax = 0;
        int[] lFaces = (face == -1 ? new int[6] { Front, Back, Right, Left, Up, Down } : new int[1] { face });
        foreach (int f in lFaces)
        {
            Vector3Int positionFace = lFacesPatron[f].positionFace * (dimension - 1);
            Vector3Int direction2Face = lFacesPatron[f].direction2Face;
            Vector3Int direction3Face = lFacesPatron[f].direction3Face;

            int score = 0, alpha = 0, beta = 0;
            for (int j = 0; j < dimension; j++)
            {
                for (int k = 0; k < dimension; k++)
                {
                    Vector3Int position = positionFace + j * direction2Face + k * direction3Face;
                    alpha += (cube[position.x * ix + position.y * iy + position.z * iz + f] == couleurCouronne ? 0 : 1);
                    for (int f2 = 0; f2 < 6; f2++)
                    {
                        matriceFace[k * iy + j * iz + f2] = cube[position.x * ix + position.y * iy + position.z * iz + lFacesMatrices[f, f2]];
                    }
                }
            }
            for (int i = 1; i < dimension; i++)
            {
                beta += (matriceFace[(i - 1) * iy + 0 * iz + Up] == matriceFace[i * iy + 0 * iz + Up] ? 0 : 1);
                beta += (matriceFace[0 * iy + (i - 1) * iz + Left] == matriceFace[0 * iy + i * iz + Left] ? 0 : 1);
                beta += (matriceFace[(i - 1) * iy + (dimension - 1) * iz + Down] == matriceFace[i * iy + (dimension - 1) * iz + Down] ? 0 : 1);
                beta += (matriceFace[(dimension - 1) * iy + (i - 1) * iz + Right] == matriceFace[(dimension - 1) * iy + i * iz + Right] ? 0 : 1);
            }

            score = alpha + beta;
            scoreMin = (score < scoreMin ? score : scoreMin);
            scoreMax = (score > scoreMax ? score : scoreMax);
        }
        return scoreMin;
    }

    int HeuristiqueCouronneBlanche(int[] cube, int dimension)
    {
        return HeuristiqueCouronne(cube, dimension, CouleurDown);
    }

    int HeuristiqueCouronneJauneEnHaut(int[] cube, int dimension)
    {
        return HeuristiqueCouronne(cube, dimension, CouleurDown, Up);
    }

    int HeuristiqueCroix(int[] cube, int dimension, int couleurHeuristique, int face = -1, int facteurBeta = 1)
    {
        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;
        int scoreMin = int.MaxValue;
        int[] lFaces = (face == -1 ? new int[6] { Front, Back, Right, Left, Up, Down } : new int[1] { face });
        foreach (int f in lFaces)
        {
            Vector3Int positionFace = lFacesPatron[f].positionFace * (dimension - 1);
            Vector3Int direction2Face = lFacesPatron[f].direction2Face;
            Vector3Int direction3Face = lFacesPatron[f].direction3Face;

            int score = 0, alpha = 0, beta = 0;
            for (int j = 0; j < dimension; j++)
            {
                for (int k = 0; k < dimension; k++)
                {
                    bool estCoin = ((j == 0 && k == 0) || (j == 0 && k == dimension - 1) || (j == dimension - 1 && k == 0) || (j == dimension - 1 && k == dimension - 1));
                    bool estAreteOuCoin = (j == 0 || k == 0 || j == dimension - 1 || k == dimension - 1);
                    if (estCoin)
                        continue;
                    Vector3Int position = positionFace + j * direction2Face + k * direction3Face;
                    int index = position.x * ix + position.y * iy + position.z * iz;
                    alpha += (cube[index + f] == couleurHeuristique ? 0 : 1);
                    if (!estAreteOuCoin)
                        continue;
                    int faceCentre = -1;
                    if (j == 0)
                        faceCentre = Up;
                    else if (k == 0)
                        faceCentre = Left;
                    else if (j == dimension - 1)
                        faceCentre = Down;
                    else if (k == dimension - 1)
                        faceCentre = Right;
                    else
                        Debug.LogError($"Erreur : le cubie à (j, k) {(j, k)} => position {position} n'est pas sur un bord ! (dim = {dimension}");
                    faceCentre = lFacesMatrices[f, faceCentre];

                    Vector3Int positionFaceCentre = lFacesPatron[faceCentre].positionFace * (dimension - 1);
                    Vector3Int positionCentre = positionFaceCentre + (dimension / 2) * lFacesPatron[faceCentre].direction2Face + (dimension / 2) * lFacesPatron[faceCentre].direction3Face;
                    beta += (cube[index + faceCentre] == cube[positionCentre.x * ix + positionCentre.y * iy + positionCentre.z * iz + faceCentre] ? 0 : 1);
                }
            }
            score = alpha + beta * facteurBeta;
            scoreMin = (score < scoreMin ? score : scoreMin);
        }
        return scoreMin;
    }

    int HeuristiqueCroixBlancsEnBas(int[] cube, int dimension)
    {
        return HeuristiqueCroix(cube, dimension, CouleurDown, Down);
    }

    int HeuristiqueCroixJauneEnHaut(int[] cube, int dimension)
    {
        return HeuristiqueCroix(cube, dimension, CouleurDown, Up);
    }

    int HeuristiqueCroixJauneEnHautSansPlacement(int[] cube, int dimension)
    {
        return HeuristiqueCroix(cube, dimension, CouleurDown, Up, 0);
    }

    int HeuristiqueSecondeCouronne(int[] cube, int dimension, int couleurCouronne)
    {
        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;
        int scoreMin = int.MaxValue;
        for (int f = 0; f < 6; f++)
        {
            Vector3Int positionFace = lFacesPatron[f].positionFace * (dimension - 1);
            Vector3Int direction1Face = lFacesPatron[f].direction1Face;
            Vector3Int direction2Face = lFacesPatron[f].direction2Face;
            Vector3Int direction3Face = lFacesPatron[f].direction3Face;

            int score = 0, alpha = 0, beta = 0;
            for (int j = 0; j < dimension; j++)
            {
                for (int k = 0; k < dimension; k++)
                {
                    Vector3Int position = positionFace + j * direction2Face + k * direction3Face;
                    int indexSommet = position.x * ix + position.y * iy + position.z * iz;
                    alpha += (cube[indexSommet + f] == couleurCouronne ? 0 : 1);
                    bool estAreteOuCoin = (j == 0 || k == 0 || j == dimension - 1 || k == dimension - 1);
                    if (!estAreteOuCoin)
                        continue;
                    for (int i=1; i<dimension-1; i++)
                    {
                        Vector3Int positionArete = position + i*direction1Face;
                        int indexArete = positionArete.x * ix + positionArete.y * iy + positionArete.z * iz;
                        if (j == 0)
                            beta += (cube[indexSommet + lFacesMatrices[f, Up]] == cube[indexArete + lFacesMatrices[f, Up]] ? 0 : 1);
                        if (k == 0)
                            beta += (cube[indexSommet + lFacesMatrices[f, Left]] == cube[indexArete + lFacesMatrices[f, Left]] ? 0 : 1);
                        if (j == dimension - 1)
                            beta += (cube[indexSommet + lFacesMatrices[f, Down]] == cube[indexArete + lFacesMatrices[f, Down]] ? 0 : 1);
                        if (k == dimension - 1)
                            beta += (cube[indexSommet + lFacesMatrices[f, Right]] == cube[indexArete + lFacesMatrices[f, Right]] ? 0 : 1);
                    }
                }
            }
            score = alpha + beta;
            scoreMin = (score < scoreMin ? score : scoreMin);
        }
        return scoreMin;
    }

    int HeuristiqueSecondeCouronneBlanche(int[] cube, int dimension)
    {
        return HeuristiqueSecondeCouronne(cube, dimension, CouleurDown);
    }

    int HeuristiquePlacementCoinsJaunesSansOrientation(int[] cube, int dimension)
    {
        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;

        int score = 0;
        foreach ((int x, int y, int z) in new (int, int, int)[] { (0, dimension-1, 0), (dimension-1, dimension-1, 0), (0, dimension - 1, dimension - 1), (dimension - 1, dimension - 1, dimension - 1) })
        {
            int index = x * ix + y * iy + z * iz;
            HashSet<int> sCouleursCoins = new();
            for (int f2 = 0; f2 < 6; f2++)
            {
                if (cube[index + f2] == -1)
                    continue;
                sCouleursCoins.Add(cube[index + f2]);
            }
            bool correct = (sCouleursCoins.Contains(CouleurDown));
            if ((x, y, z) == (0, dimension - 1, 0))
            {
                correct &= sCouleursCoins.Contains(cube[dimension / 2 * ix + dimension / 2 * iy + Front]);
                correct &= sCouleursCoins.Contains(cube[dimension / 2 * iy + dimension / 2 * iz + Left]);
            }
            else if ((x, y, z) == (dimension - 1, dimension - 1, 0))
            {
                correct &= sCouleursCoins.Contains(cube[dimension / 2 * ix + dimension / 2 * iy + Front]);
                correct &= sCouleursCoins.Contains(cube[(dimension-1)*ix + dimension / 2 * iy + dimension / 2 * iz + Right]);
            }
            else if ((x, y, z) == (0, dimension - 1, dimension - 1))
            {
                correct &= sCouleursCoins.Contains(cube[dimension / 2 * ix + dimension / 2 * iy + (dimension-1)*iz + Back]);
                correct &= sCouleursCoins.Contains(cube[dimension / 2 * iy + dimension / 2 * iz + Left]);
            }
            else if ((x, y, z) == (dimension - 1, dimension - 1, dimension - 1))
            {
                correct &= sCouleursCoins.Contains(cube[dimension / 2 * ix + dimension / 2 * iy + (dimension - 1) * iz + Back]);
                correct &= sCouleursCoins.Contains(cube[(dimension - 1) * ix + dimension / 2 * iy + dimension / 2 * iz + Right]);
            }
            score += (correct ? 0 : 1);
        }
        return score;
    }
};