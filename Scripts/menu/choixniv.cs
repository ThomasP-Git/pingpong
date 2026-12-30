using UnityEngine;
using UnityEngine.SceneManagement;
public class choixniv : MonoBehaviour
{
    public void LoadScene(string scenename)
    {
        SceneManager.LoadScene(scenename);
    }
}
