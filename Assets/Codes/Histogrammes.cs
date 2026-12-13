using UnityEngine;
using System.Linq;

public partial class RubiksCubeHolder
{
    void MAJHistogrammes()
    {
        int ix = dimensionCube * dimensionCube, iy = dimensionCube;
        for (int face=0; face<6; face++)
        {
            Vector3Int positionFace = lFacesPatron[face].positionFace * (dimensionCube - 1);
            Vector3Int direction2Face = lFacesPatron[face].direction2Face;
            Vector3Int direction3Face = lFacesPatron[face].direction3Face;
            int[] lFrequences = new int[6] {0, 0, 0, 0, 0, 0};     
            for (int j=0; j<dimensionCube; j++)
            {
                for (int k=0; k<dimensionCube; k++)
                {
                    Vector3Int position = positionFace + j*direction2Face + k*direction3Face;
                    lFrequences[cubeCubies[position.x*ix + position.y*iy + position.z].lStickers[face]]++;
                }
            }
            int frequenceMax = dimensionCube*dimensionCube;//lFrequences.Max();
            for (int f2=0; f2<6; f2++)
            {
                lSlidersHistogrammes[6*face+f2].value = (float)lFrequences[f2]/(frequenceMax);
            }
        }
    }
}
