using UnityEngine;

public class play : MonoBehaviour
{
    public GameObject choixniv;

    public GameObject menu;
    public void Ouvrir()
    {
        choixniv.SetActive(true);
        menu.SetActive(false);
    }
}
