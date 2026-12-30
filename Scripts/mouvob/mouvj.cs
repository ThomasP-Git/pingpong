using UnityEngine;
using UnityEngine.SceneManagement;

public class mouvj : MonoBehaviour
{
    public float speed = 10f;

    private float move;

    public Rigidbody2D body;

    public Transform balle;

    private float direction;

    private float limiteY = 5.5f;

    public bool ia;

    // Update is called once per frame
    void FixedUpdate()
    {
        if (SceneManager.GetActiveScene().name == "jeucube")
        {
            speed = 15f;
        }
        else
        {
            speed = 10f;
        }
        if (!ia)
        {
            move = Input.GetAxis("Vertical");
            body.linearVelocity = new Vector2 (body.linearVelocity.x, move * speed);
            float y = Mathf.Clamp(body.position.y, -limiteY, limiteY);
            body.position = new Vector2(body.position.x, y);

        }
        else if (ia)
        {
            
            float ecart = balle.position.y - transform.position.y;
            float vitesseY = Mathf.Clamp(ecart * 5f, -speed, speed);
            body.linearVelocity = new Vector2(0f, vitesseY);

            float y = Mathf.Clamp(body.position.y, -limiteY, limiteY);
            body.position = new Vector2(body.position.x, y);

        }        
    }
}
