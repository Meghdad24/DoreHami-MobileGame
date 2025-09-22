using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D rb2D;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Boundary"))
            Destroy(gameObject);
    }

    // Inside a C# script attached to your bouncing object
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
            PassAway();

        if (collision.gameObject.CompareTag("Wall"))
        {
            Vector2 wallNormal = collision.contacts[0].normal;
            Vector2 newVelocity = Vector2.Reflect(rb2D.linearVelocity, wallNormal);
            rb2D.linearVelocity = newVelocity;
        }
    }

    private void PassAway()
    {
        Destroy(gameObject);
    }
}