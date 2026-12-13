using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;
using System.IO;

public partial class RubiksCubeHolder
{
    void CreerCube(bool creationForcee = false)
    {
        bool conditionDimensionMaxCubeComplet = (dimensionMaxCubeCompletAvant != dimensionMaxCubeComplet &&
                                                ((dimensionMaxCubeCompletAvant > dimensionMaxCubeComplet && dimensionMaxCubeComplet < dimensionCube && dimensionCube < dimensionMaxCubeCompletAvant) ||
                                                (dimensionMaxCubeCompletAvant < dimensionMaxCubeComplet && dimensionMaxCubeCompletAvant < dimensionCube && dimensionCube < dimensionMaxCubeComplet))) ;
        if (dimensionCubeAvant != dimensionCube || conditionDimensionMaxCubeComplet || creationForcee)
        {
            while (cube.transform.childCount > 0)
                DestroyImmediate(cube.transform.GetChild(0).gameObject);

            cubeCubies = new Cubie[dimensionCube * dimensionCube * dimensionCube];
            int ix = dimensionCube * dimensionCube, iy = dimensionCube;
            for (int z = 0; z < dimensionCube; z++)
            {
                for (int y = 0; y < dimensionCube; y++)
                {
                    if (dimensionCube <= dimensionMaxCubeComplet || (z == 0 || z == dimensionCube - 1))
                    {
                        for (int x = 0; x < dimensionCube; x++)
                        {
                            cubeCubies[x * ix + y * iy + z] = CreerCubieComplet(x, y, z, dimensionCube);
                        }
                    }
                    else if (y < dimensionCube-1)
                    {
                        cubeCubies[0 * ix + (dimensionCube-1-y) * iy + z] = CreerCubieComplet(0, dimensionCube-1-y, z, dimensionCube);
                        cubeCubies[(dimensionCube-1-y) * ix + (dimensionCube-1) * iy + z] = CreerCubieComplet(dimensionCube - 1 - y, dimensionCube - 1, z, dimensionCube);
                        cubeCubies[(dimensionCube-1) * ix + y * iy + z] = CreerCubieComplet(dimensionCube-1, y, z, dimensionCube);
                        cubeCubies[y * ix + 0 * iy + z] = CreerCubieComplet(y, 0, z, dimensionCube);
                    }
                }
            }
            

            MAJCube(taille: true, position: true, rotation: true);
            MAJVisibiliteCubeNoirCentral();
            CreerPatron(true);
            CreerMouvementsAutorises();
            lMouvementsAFaire2D.Clear(); iMouvementEnCours = -1; iMouvementEnCoursTotal = -1;
            mouvementEnCours = false; attenteMouvementEnCours = false;
            MAJNbCoupsMelange();
            MAJLangueSysteme();
            dimensionCubeAvant = dimensionCube;
            dimensionMaxCubeCompletAvant = dimensionMaxCubeComplet;
        }

        if (ecartementCubiesAvant != ecartementCubies)
            MAJCube(taille: true, position: true, rotation: false);
        if (tailleCubeAvant != tailleCube)
            MAJCube(taille: true, position: true, rotation: false);
        if ((xCubeAvant != xCube) || (yCubeAvant != yCube) || (zCubeAvant != zCube) || (xOrientationCubeAvant != xOrientationCube) || (yOrientationCubeAvant != yOrientationCube) || (zOrientationCubeAvant != zOrientationCube))
            MAJCube(taille: true, position: true, rotation: true);
        if (tailleCubiesExterieursAvant != tailleCubiesExterieurs)
            MAJCube(taille: true, position: true, rotation: false);
        if (modeAutoTailleCubiesExterieursAvant != modeAutoTailleCubiesExterieurs)
            MAJCube(taille: true, position: true, rotation: false);
    }

    void MAJCube(bool taille, bool position, bool rotation, bool lancerMouvement=false)
    {
        if (modeAutoTailleCubiesExterieurs)
            tailleCubiesExterieurs = (dimensionCube < 4 ? 1 : dimensionCube / 3.5f);
        float tailleCubies = (dimensionCube > 1 ? tailleCube / (dimensionCube - 2 + 2 * tailleCubiesExterieurs) : tailleCube);
        float debut = -tailleCube / 2f + tailleCubies / 2f;
        if (position)
            cube.transform.localPosition = new Vector3(xCube, yCube, zCube);
        if (rotation)
            cube.transform.localRotation = Quaternion.Euler(xOrientationCube, yOrientationCube, zOrientationCube);
        int ix = dimensionCube * dimensionCube, iy = dimensionCube;

        void MAJ(int x, int y, int z)
        {
            Cubie cubie = cubeCubies[x * ix + y * iy + z];
            GameObject cubieGO = cubie.cubie;
            if (taille)
            {
                float distortionX = (cubie.distortionX ? tailleCubiesExterieurs : 1);
                float distortionY = (cubie.distortionY ? tailleCubiesExterieurs : 1);
                float distortionZ = (cubie.distortionZ ? tailleCubiesExterieurs : 1);
                cubieGO.transform.localScale = new Vector3(tailleCubies / ecartementCubies * distortionX, tailleCubies / ecartementCubies * distortionY, tailleCubies / ecartementCubies * distortionZ);
                float margeX = (couvrementStickers + distortionX - 1f) / distortionX;
                float margeY = (couvrementStickers + distortionY - 1f) / distortionY;
                float margeZ = (couvrementStickers + distortionZ - 1f) / distortionZ;
                foreach ((int f, float margeWidth, float margeHeight, float margeDepth) in new (int, float, float, float)[] { (Front, margeX, margeY, margeZ), (Back, margeX, margeY, margeZ), (Right, margeZ, margeY, margeX), (Left, margeZ, margeY, margeX), (Up, margeX, margeZ, margeY), (Down, margeX, margeZ, margeY) })
                {
                    if (cubie.lStickersGO[f] != null)
                        cubie.lStickersGO[f].transform.localScale = new Vector3(margeWidth, margeHeight, margeDepth * epaisseurStickers);
                }
            }
            if (position)
            {
                float posX = (x == 0 ? (tailleCubiesExterieurs - 1) / 2f : (x < dimensionCube - 1 ? tailleCubiesExterieurs + x - 1 : dimensionCube - 2 + tailleCubiesExterieurs + (tailleCubiesExterieurs - 1) / 2f));
                float posY = (y == 0 ? (tailleCubiesExterieurs - 1) / 2f : (y < dimensionCube - 1 ? tailleCubiesExterieurs + y - 1 : dimensionCube - 2 + tailleCubiesExterieurs + (tailleCubiesExterieurs - 1) / 2f));
                float posZ = (z == 0 ? (tailleCubiesExterieurs - 1) / 2f : (z < dimensionCube - 1 ? tailleCubiesExterieurs + z - 1 : dimensionCube - 2 + tailleCubiesExterieurs + (tailleCubiesExterieurs - 1) / 2f));
                if (lancerMouvement)
                    cubie.positionTarget = new Vector3(debut + posX * tailleCubies, debut + posY * tailleCubies, debut + posZ * tailleCubies);
                else
                    cubieGO.transform.localPosition = new Vector3(debut + posX * tailleCubies, debut + posY * tailleCubies, debut + posZ * tailleCubies);
            }
            if (rotation)
                cubieGO.transform.localRotation = Quaternion.identity;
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
        ColorierCube(true, cubeCubies, dimensionCube);

        ecartementCubiesAvant = ecartementCubies;
        tailleCubeAvant = tailleCube;
        xCubeAvant = xCube; yCubeAvant = yCube; zCubeAvant = zCube;
        xOrientationCubeAvant = xOrientationCube; yOrientationCubeAvant = yOrientationCube; zOrientationCubeAvant = zOrientationCube;
        tailleCubiesExterieursAvant = tailleCubiesExterieurs;
        modeAutoTailleCubiesExterieursAvant = modeAutoTailleCubiesExterieurs;
        dimensionMaxCubeCompletAvant = dimensionMaxCubeComplet;
    }
};