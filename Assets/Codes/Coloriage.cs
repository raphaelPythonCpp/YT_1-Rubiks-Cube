using UnityEngine;

public partial class RubiksCubeHolder
{
    public void ColorierCube(bool changementCube, Cubie[] cubeCubies, int dimensionCube)
    {
        if (changementCube)
            ColorierCubies();
        else if (intensiteAvant != intensite || intensiteRAvant != intensiteR || intensiteGAvant != intensiteG || intensiteBAvant != intensiteB || debutIntensiteR != debutIntensiteRAvant || debutIntensiteG != debutIntensiteGAvant || debutIntensiteB != debutIntensiteBAvant)
            ColorierCubies();
    }

    public void ColorierCubies()
    {
        int ix = dimensionCube * dimensionCube, iy = dimensionCube; 
        void Colorier(int x, int y, int z)
        {
            Cubie cubie = cubeCubies[x * ix + y * iy + z];
            GameObject cubeNoirCentral = cubie.cubeNoirCentral;
            float c = (dimensionCube > 1 ? new Vector3(x, y, z).sqrMagnitude / new Vector3(dimensionCube - 1, dimensionCube - 1, dimensionCube - 1).sqrMagnitude : 0.5f);
            cubeNoirCentral.transform.GetComponent<MeshRenderer>().material.color = lCouleurs[CouleurCubeCentral] + new Color(intensite * (debutIntensiteR + intensiteR * c) % 1, intensite * (debutIntensiteG + intensiteG * c) % 1, intensite * (debutIntensiteB + intensiteB * c) % 1);
        }
        for (int z = 0; z < dimensionCube; z++)
        {
            for (int y = 0; y < dimensionCube; y++)
            {
                if (dimensionCube <= dimensionMaxCubeComplet || (z == 0 || z == dimensionCube - 1))
                {
                    for (int x = 0; x < dimensionCube; x++)
                    {
                        Colorier(x, y, z);
                    }
                }
                else if (y < dimensionCube - 1)
                {
                    Colorier(0, dimensionCube - 1 - y, z);
                    Colorier(dimensionCube - 1 - y, dimensionCube - 1, z);
                    Colorier(dimensionCube - 1, y, z);
                    Colorier(y, 0, z);
                }
            }
        }
        intensiteAvant = intensite;
        intensiteRAvant = intensiteR;
        debutIntensiteRAvant = debutIntensiteR;
        intensiteGAvant = intensiteG;
        debutIntensiteGAvant = debutIntensiteG;
        intensiteBAvant = intensiteB;
        debutIntensiteBAvant = debutIntensiteB;
    }
}
