using UnityEngine;

public class Cubie
{
    public GameObject cubie = null, cubeNoirCentral = null;
    public GameObject[] lStickersGO = null;
    public int[] lStickers;
    public bool visible, distortionX, distortionY, distortionZ;
    public Quaternion rotationDepart, rotationTarget;
    public Vector3 positionDepart, positionTarget;
    public float facteurRotation, angleTotal, angleParcouru;
    public Vector3 axeRotation;
    public bool bouge;
    public Cubie(GameObject cubie, GameObject cubeNoirCentral, GameObject[] lStickersGO, int[] lStickers, bool visible, bool distortionX, bool distortionY, bool distortionZ)
    {
        this.cubie = cubie;
        this.cubeNoirCentral = cubeNoirCentral;
        this.lStickersGO = lStickersGO;
        this.lStickers = lStickers;
        this.visible = visible;
        this.distortionX = distortionX;
        this.distortionY = distortionY;
        this.distortionZ = distortionZ;
    }
};