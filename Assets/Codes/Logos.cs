using UnityEngine;

public partial class RubiksCubeHolder
{
    public void AfficherLogos()
    {
        if (iPaireLogosAvant != iPaireLogos)
        {
            iPaireLogosAvant = iPaireLogos;
            imageLogo1.GetComponent<UnityEngine.UI.Image>().sprite = lLogos[2 * iPaireLogos];
            imageLogo2.GetComponent<UnityEngine.UI.Image>().sprite = lLogos[2 * iPaireLogos + 1];
        }
    }
};