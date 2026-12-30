using UnityEngine;
public class quitte : MonoBehaviour
{
    public GameObject quitter;

    public GameObject menu;

    public void Fermer()
    {
        quitter.SetActive(true);
        menu.SetActive(false);
    }
}
