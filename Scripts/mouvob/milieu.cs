using UnityEngine;

public class milieu : MonoBehaviour
{
    public float speed = 10f;

    public Rigidbody2D body;

    public Transform haut;

    public Transform bas;

    public Transform centre;

    private Transform cible;


    void Start()
    {
        body.position = centre.position;
        cible = haut;
    }

    void FixedUpdate()
    {
        Vector2 pose = Vector2.MoveTowards( body.position, cible.position, speed*Time.fixedDeltaTime);
        body.MovePosition(pose);

        if (Vector2.Distance (body.position, cible.position) <= 0.05)
        {
            cible = (cible == haut) ? bas : haut;
        }
    }
}
