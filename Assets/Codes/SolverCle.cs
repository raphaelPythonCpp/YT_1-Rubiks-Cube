using UnityEngine;

public partial class RubiksCubeHolder
{
    ulong CleCubeEssai(int[] cube, int dimension)
    {
        int ix = dimension * dimension * 6, iy = dimension * 6, iz = 6;
        ulong cle = 0;
        if (cleVersionON3) //4-5 fois plus rapide que la version 'face' pour un 2x2x2, mais ça peut changer pour dim plus grand ?
        {
            for (int x = 0; x < dimension; x++)
            {
                for (int y = 0; y < dimension; y++)
                {
                    for (int z = 0; z < dimension; z++)
                    {
                        if (!((x == 0) || (y == 0) || (z == 0) || (x == dimension - 1) || (y == dimension - 1) || (z == dimension - 1)))
                            continue;
                        for (int f = 0; f < 6; f++)
                        {
                            int c = cube[x * ix + y * iy + z * iz + f];
                            if (c != -1)
                                cle += cle * 6 + (ulong)c;
                        }
                    }
                }
            }
        }
        else
        {
            for (int f = 0; f < 6; f++)
            {
                Vector3Int positionFace = lFacesPatron[f].positionFace * (dimension - 1);
                Vector3Int direction2Face = lFacesPatron[f].direction2Face;
                Vector3Int direction3Face = lFacesPatron[f].direction3Face;
                for (int i = 0; i < dimension; i++)
                {
                    for (int j = 0; j < dimension; j++)
                    {
                        Vector3Int position = positionFace + i * direction2Face + j * direction3Face;
                        cle = (cle * 6) + (ulong)cube[position.x * ix + position.y * iy + position.z * iz + f];
                    }
                }
            }
        }

        return cle;
    }
}