using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


public class point : MonoBehaviour
{
    public GameObject sombre;
    public mouvb deplacement;
    public Rigidbody2D body;
    public Transform ball;

    public Transform but1;

    public Transform but2;

    public Transform j1;

    public Transform j2;

    public TMP_Text score;

    public TMP_Text gagne;

    private float scorej1 = 0;

    private float scorej2 = 0;


    void Start()
    {
        score.text = scorej1 + " - " + scorej2;
    }

    void restart()

    {
        if (SceneManager.GetActiveScene().name == "jeucube")
        {
        deplacement.speed = 8f;
        ball.position = new Vector2(0, 0);
        j1.position = new Vector2(-8, 0);
        j2.position = new Vector2(8, 0);
        }
        else
        {
        deplacement.speed = 8f;
        ball.position = new Vector2(0, 0);
        j1.position = new Vector2(-17, 0);
        j2.position = new Vector2(17, 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("but1"))
        {
            restart();
            scorej2++;
            score.text = scorej1 + " - " + scorej2;
        }
        else if (c.CompareTag("but2"))
        {
            restart();
            scorej1++;
            score.text = scorej1 + " - " + scorej2;         
        }
    }

    void FixedUpdate()
    {
        fin();
    }

    void fin()
    {
        if (scorej1 == 5)
        {
            gagne.text = "Joueur 1 a gagné !";
            sombre.SetActive(true);
            restart();
        }
        else if (scorej2 == 5)
        {
            gagne.text = "Joueur 2 a gagné !";
            sombre.SetActive(true);
            restart();
        }
    }

    public void LoadScene(string nomscene)
    {
        SceneManager.LoadScene(nomscene);
    }
}
