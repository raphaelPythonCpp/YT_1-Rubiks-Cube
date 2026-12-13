using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class RubiksCubeHolder
{
    GameObject prefabCube, prefabSticker;
    Material materialDeBase;
    readonly Func<int, int, int, int, bool>[] lConditionsStickers =
    {
        (x, y, z, n) => (z == 0),
        (x, y, z, n) => (z == n-1),
        (x, y, z, n) => (x == n-1),
        (x, y, z, n) => (x == 0),
        (x, y, z, n) => (y == n-1),
        (x, y, z, n) => (y == 0)
    };
    Dictionary<Color, int> dicoFaces = new() { { Color.clear, -1 } };

    void InitialiserCreateurCubies()
    {
        Shader shaderHDRP = Shader.Find("HDRP/Lit");
        materialDeBase = new Material(shaderHDRP);

        prefabCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        prefabCube.GetComponent<MeshRenderer>().material = materialDeBase;
        prefabCube.transform.position = new Vector3(0, 0, 0);
        prefabCube.transform.localScale = new Vector3(1, 1, 1);
        prefabCube.transform.localRotation = Quaternion.identity;
        prefabCube.transform.name = "PrefabCube";
        prefabCube.SetActive(false);

        prefabSticker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        prefabSticker.transform.localRotation = Quaternion.identity;
        prefabSticker.GetComponent<MeshRenderer>().material = materialDeBase;
        prefabSticker.transform.name = "PrefabSticker";
        prefabSticker.SetActive(false);
    }

    (GameObject, GameObject, GameObject[]) CreerCubie(int[] lStickers, GameObject[] lStickersGO = null, GameObject cubie = null, GameObject cubeNoirCentral = null)
    {
        if (cubie == null)
        {
            prefabCube.SetActive(true);
            cubie = new GameObject("Cubie");
            cubie.transform.SetParent(cube.transform);
            prefabCube.SetActive(false);
        }

        if (cubeNoirCentral == null)
        {
            cubeNoirCentral = Instantiate(prefabCube, cubie.transform);
            cubeNoirCentral.SetActive(true);
        }

        if (lStickersGO == null)
        {
            prefabSticker.SetActive(true);
            lStickersGO = new GameObject[6];
            if (lStickers[Front] != -1)
            {
                GameObject stickerGO = Instantiate(prefabSticker, cubie.transform);
                stickerGO.transform.localPosition = new Vector3(0, 0, -0.5f);
                stickerGO.transform.localEulerAngles = new Vector3(0, 0, 0);
                lStickersGO[Front] = stickerGO;
            }
            if (lStickers[Back] != -1)
            {
                GameObject stickerGO = Instantiate(prefabSticker, cubie.transform);
                stickerGO.transform.localPosition = new Vector3(0, 0, 0.5f);
                stickerGO.transform.localEulerAngles = new Vector3(0, 0, 0);
                lStickersGO[Back] = stickerGO;
            }
            if (lStickers[Right] != -1)
            {
                GameObject stickerGO = Instantiate(prefabSticker, cubie.transform);
                stickerGO.transform.localPosition = new Vector3(0.5f, 0, 0);
                stickerGO.transform.localEulerAngles = new Vector3(0, 90, 0);
                lStickersGO[Right] = stickerGO;
            }
            if (lStickers[Left] != -1)
            {
                GameObject stickerGO = Instantiate(prefabSticker, cubie.transform);
                stickerGO.transform.localPosition = new Vector3(-0.5f, 0, 0);
                stickerGO.transform.localEulerAngles = new Vector3(0, -90, 0);
                lStickersGO[Left] = stickerGO;
            }
            if (lStickers[Up] != -1)
            {
                GameObject stickerGO = Instantiate(prefabSticker, cubie.transform);
                stickerGO.transform.localPosition = new Vector3(0, 0.5f, 0);
                stickerGO.transform.localEulerAngles = new Vector3(-90, 0, 0);
                lStickersGO[Up] = stickerGO;
            }
            if (lStickers[Down] != -1)
            {
                GameObject stickerGO = Instantiate(prefabSticker, cubie.transform);
                stickerGO.transform.localPosition = new Vector3(0, -0.5f, 0);
                stickerGO.transform.localEulerAngles = new Vector3(90, 0, 0);
                lStickersGO[Down] = stickerGO;
            }
            prefabSticker.SetActive(false);
        }

        for (int f=0; f<6; f++)
        {
            GameObject stickerGO = lStickersGO[f];
            if (stickerGO == null)
                continue;
            stickerGO.transform.localScale = new Vector3(couvrementStickers, couvrementStickers, epaisseurStickers);
        }

        for (int f=0; f<6; f++)
        {
            if (lStickers[f] == -1)
                continue;
            lStickersGO[f].transform.GetComponent<MeshRenderer>().material.color = lCouleurs[lStickers[f]];
        }
        cubeNoirCentral.transform.GetComponent<MeshRenderer>().material.color = lCouleurs[CouleurCubeCentral];

        return (cubie, cubeNoirCentral, lStickersGO);
    }

    void CreerCubies()
    {
        bool conditionCouleurs = (lCouleursAvant == null || !lCouleursAvant.SequenceEqual(lCouleurs));
        if (conditionCouleurs && lCouleursAvant != null && lCouleursAvant.Length != lCouleurs.Length)
        {
            lCouleurs = (Color[])lCouleursAvant.Clone();
            conditionCouleurs = false;
        }

        if (couvrementStickersAvant != couvrementStickers || epaisseurStickersAvant != epaisseurStickers || conditionCouleurs)
        {
            MAJCubies();
            MAJPatron(taille: true, position: true, rotation: false, couleur: conditionCouleurs);
        }
        if (visibiliteCubeNoirCentralCubiesAvant != visibiliteCubeNoirCentralCubies)
        {
            MAJVisibiliteCubeNoirCentral();
        }
    }

    void MAJCubies()
    {
        int ix = dimensionCube * dimensionCube, iy = dimensionCube;
        void MAJ(int x, int y, int z)
        {
            bool estSurFace = (x == 0 || y == 0 || z == 0 || x == dimensionCube - 1 || y == dimensionCube - 1 || z == dimensionCube - 1);
            if (!estSurFace && dimensionCube > dimensionMaxCubeComplet)
                cubeCubies[x * ix + y * iy + z] = null;
            else
            {
                Cubie cubie = cubeCubies[x * ix + y * iy + z];
                (GameObject nouveauCubie, GameObject nouveauCubeNoirCentral, GameObject[] lStickersGO) = CreerCubie(cubie.lStickers, cubie.lStickersGO, cubie.cubie, cubie.cubeNoirCentral);
                cubie.cubie = nouveauCubie;
                cubie.cubeNoirCentral = nouveauCubeNoirCentral;
                cubie.lStickersGO = lStickersGO;
            }
        }
        for (int z = 0; z < dimensionCube; z++)
        {
            for (int y = 0; y < dimensionCube; y++)
            {
                if (dimensionCube <= dimensionMaxCubeComplet || (z == 0 || z == dimensionCube - 1))
                {
                    for (int x = 0; x < dimensionCube; x++)
                    {
                        MAJ(x, y, z);
                    }
                }
                else if (y < dimensionCube - 1)
                {
                    MAJ(0, dimensionCube - 1 - y, z);
                    MAJ(dimensionCube - 1 - y, dimensionCube - 1, z);
                    MAJ(dimensionCube - 1, y, z);
                    MAJ(y, 0, z);
                }
            }
        }
        MAJCube(taille: true, position: true, rotation: false);
        couvrementStickersAvant = couvrementStickers;
        epaisseurStickersAvant = epaisseurStickers;
        lCouleursAvant = (Color[])lCouleurs.Clone();
        dicoFaces = new() { { Color.clear, -1 } };
        for (int f=0; f<6; f++)
        {
            if (dicoFaces.ContainsKey(lCouleurs[f]))
                continue;
            dicoFaces.Add(lCouleurs[f], f);
        }
    }

    Cubie CreerCubieComplet(int x, int y, int z, int dimensionCube)
    {
        bool visible = ((x == 0) || (y == 0) || (z == 0) || (x == dimensionCube - 1) || (y == dimensionCube - 1) || (z == dimensionCube - 1));
        if (!visible && dimensionCube > dimensionMaxCubeComplet)
            return null;
        int[] lStickers = new int[6];
        for (int i = 0; i < 6; i++)
        {
            lStickers[i] = (lConditionsStickers[i](x, y, z, dimensionCube) ? i : -1);
        }
        (GameObject cubie, GameObject cubeNoirCentral, GameObject[] lStickersGO) = CreerCubie(lStickers);
        bool distortionX = (x == 0 || x == dimensionCube - 1);
        bool distortionY = (y == 0 || y == dimensionCube - 1);
        bool distortionZ = (z == 0 || z == dimensionCube - 1);
        return new(cubie, cubeNoirCentral, lStickersGO, lStickers, visible, distortionX, distortionY, distortionZ);
    }

    void MAJVisibiliteCubeNoirCentral()
    {
        int ix = dimensionCube * dimensionCube, iy = dimensionCube;
        void MAJ(int x, int y, int z)
        {
            bool estSurFace = (x == 0 || y == 0 || z == 0 || x == dimensionCube - 1 || y == dimensionCube - 1 || z == dimensionCube - 1);
            Cubie cubie = cubeCubies[x * ix + y * iy + z];
            if (visibiliteCubeNoirCentralCubies == TypesVisibilite.Visible || (visibiliteCubeNoirCentralCubies == TypesVisibilite.SemiVisible && estSurFace))
                cubie.cubeNoirCentral.SetActive(true);
            else
                cubie.cubeNoirCentral.SetActive(false);
        }
        for (int z = 0; z < dimensionCube; z++)
        {
            for (int y = 0; y < dimensionCube; y++)
            {
                if (dimensionCube <= dimensionMaxCubeComplet || (z == 0 || z == dimensionCube - 1))
                {
                    for (int x = 0; x < dimensionCube; x++)
                    {
                        MAJ(x, y, z);
                    }
                }
                else if (y < dimensionCube - 1)
                {
                    MAJ(0, dimensionCube - 1 - y, z);
                    MAJ(dimensionCube - 1 - y, dimensionCube - 1, z);
                    MAJ(dimensionCube - 1, y, z);
                    MAJ(y, 0, z);
                }
            }
        }
        visibiliteCubeNoirCentralCubiesAvant = visibiliteCubeNoirCentralCubies;
    }
};