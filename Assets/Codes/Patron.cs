using System;
using System.Collections.Generic;
using UnityEngine;

public partial class RubiksCubeHolder
{
    readonly (Vector3Int positionFace, Vector3Int direction1Face, Vector3Int direction2Face, Vector3Int direction3Face, Vector2Int positionPatron)[] lFacesPatron =
    {
        (new Vector3Int(0, 1, 0), new Vector3Int(0, 0, 1), new Vector3Int(0, -1, 0), new Vector3Int(1, 0, 0), new Vector2Int(0, 0)),
        (new Vector3Int(1, 1, 1), new Vector3Int(0, 0, -1), new Vector3Int(0, -1, 0), new Vector3Int(-1, 0, 0), new Vector2Int(2, 0)),
        (new Vector3Int(1, 1, 0), new Vector3Int(-1, 0, 0), new Vector3Int(0, -1, 0), new Vector3Int(0, 0, 1), new Vector2Int(1, 0)),
        (new Vector3Int(0, 1, 1), new Vector3Int(1, 0, 0), new Vector3Int(0, -1, 0), new Vector3Int(0, 0, -1), new Vector2Int(-1, 0)),
        (new Vector3Int(0, 1, 1), new Vector3Int(0, -1, 0), new Vector3Int(0, 0, -1), new Vector3Int(1, 0, 0), new Vector2Int(0, 1)),
        (new Vector3Int(0, 0, 0), new Vector3Int(0, 1, 0), new Vector3Int(0, 0, 1), new Vector3Int(1, 0, 0), new Vector2Int(0, -1))
    }; 

    void CreerPatron(bool changementDeDimension)
    {
        if (changementDeDimension)
        {
            while (patron.transform.childCount > 0)
                DestroyImmediate(patron.transform.GetChild(0).gameObject);

            patronStickers = new GameObject[6][];
            for (int face = 0; face < 6; face++)
            {
                patronStickers[face] = new GameObject[dimensionCube * dimensionCube + 1];
                GameObject fondFace = Instantiate(prefabStickersPatron, patron.transform);
                patronStickers[face][0] = fondFace;
                for (int i = 0; i < dimensionCube; i++)
                {
                    for (int j = 0; j < dimensionCube; j++)
                    {
                        GameObject sticker = Instantiate(prefabStickersPatron, patron.transform);
                        patronStickers[face][i*dimensionCube+j + 1] = sticker;
                    }
                }
            }
            MAJPatron(taille: true, position: true, rotation: true, couleur: true);
        }
        if (ecartementFacesAvant != ecartementFaces)
            MAJPatron(taille: true, position: true, rotation: false, couleur: false);
        if (taillePatronAvant != taillePatron)
            MAJPatron(taille: true, position: true, rotation: false, couleur: false);
        if (xPatronAvant != xPatron || yPatronAvant != yPatron)
            MAJPatron(taille: true, position: true, rotation: false, couleur: false);
    }

    void MAJPatron(bool taille, bool position, bool rotation, bool couleur)
    {
        float delta = dimensionCube != 1 ? taillePatron / dimensionCube : taillePatron;
        int ix = dimensionCube * dimensionCube, iy = dimensionCube;
        for (int face = 0; face < 6; face++)
        {
            Cubie[] matriceFace = CubiesDansFace(face, 1, 0)[0];

            Vector2 positionFacePatron = new Vector2(xPatron, yPatron) + (Vector2)lFacesPatron[face].positionPatron * (taillePatron + ecartementFaces);
            
            GameObject fondFace = patronStickers[face][0];
            RectTransform rectFondFace = fondFace.GetComponent<RectTransform>();
            if (taille)
                rectFondFace.sizeDelta = new Vector2(taillePatron, taillePatron);
            if (position)
                rectFondFace.anchoredPosition = new Vector2(positionFacePatron.x, positionFacePatron.y);
            if (rotation)
                fondFace.transform.localRotation = Quaternion.identity;
            if (couleur)
                fondFace.GetComponent<UnityEngine.UI.Image>().color = lCouleurs[CouleurCubeCentral];
            
            for (int i = 0; i < dimensionCube; i++)
            {
                for (int j = 0; j < dimensionCube; j++)
                {
                    //Changer sticker
                    GameObject stickerPatron = patronStickers[face][i*dimensionCube+j+1];
                    RectTransform rect = stickerPatron.GetComponent<RectTransform>();
                    if (taille)
                        rect.sizeDelta = new Vector2(delta * couvrementStickers, delta * couvrementStickers);
                    if (position)
                        rect.anchoredPosition = new Vector2(positionFacePatron.x + j * delta, positionFacePatron.y - i * delta); //- car le repère (y) de unity vas de bas en haut
                    if (rotation)
                        stickerPatron.transform.localRotation = Quaternion.identity;
                    //Changer couleur
                    if (couleur)
                    {
                        int couleurStickerCube = matriceFace[j*dimensionCube+i].lStickers[face];
                        stickerPatron.transform.GetComponent<UnityEngine.UI.Image>().color = lCouleurs[couleurStickerCube];
                    }

                }
            }
        }

        if (couleur)
            MAJHistogrammes();

        ecartementFacesAvant = ecartementFaces;
        taillePatronAvant = taillePatron;
        xPatronAvant = xPatron; yPatronAvant = yPatron;
    }
}
