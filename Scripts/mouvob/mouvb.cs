using UnityEngine;

public class mouvb : MonoBehaviour
{
    public float speed = 8f;

    public float acceleration = 0.5f; // touche barre++

    public Rigidbody2D body;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Mouv();
    }

    // Update is called once per frame
    public void Mouv()
    {
        float x = Random.value < 0.5f ? -1f : 1f;
        float y = Random.Range(-0.5f, 0.5f);
        body.linearVelocity = new Vector2(x, y).normalized * speed;
    }

    void FixedUpdate()
    {
        body.linearVelocity = body.linearVelocity.normalized * speed;
    }


    private void OnCollisionEnter2D(Collision2D c)
    {
        if (c.collider.CompareTag("barre"))
        {
            float hauteur = c.collider.bounds.size.y;

            float decalage = (transform.position.y - c.transform.position.y) / hauteur; // calcul pour rebond diff

            float dirX = Mathf.Sign(body.linearVelocity.x); // inverse dir

            body.linearVelocity = new Vector2(dirX, decalage * 2f).normalized * speed; // modifie le mouv

            speed = Mathf.Min(speed + acceleration); // aug v
        }
    }
    
}
