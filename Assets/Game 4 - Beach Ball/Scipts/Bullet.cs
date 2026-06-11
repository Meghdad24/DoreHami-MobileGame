using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D  rb2D;
    private Vector2 previousVelocity;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (rb2D != null)
        {
            previousVelocity = rb2D.linearVelocity;
        }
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
            {
                AudioManagerBB.instance.bulletHitBallPlay();
                PassAway();
            }

        if (collision.gameObject.CompareTag("Wall") && collision.contactCount > 0)
        {
            AudioManagerBB.instance.bulletHitWallPlay();
            Vector2 incomingVelocity = previousVelocity;

            if (incomingVelocity.sqrMagnitude <= Mathf.Epsilon)
            {
                incomingVelocity = rb2D.linearVelocity;
            }

            Vector2 wallNormal = collision.GetContact(0).normal.normalized;
            Vector2 reflectedDirection = Vector2.Reflect(incomingVelocity.normalized, wallNormal);

            rb2D.linearVelocity = reflectedDirection * incomingVelocity.magnitude;
            previousVelocity = rb2D.linearVelocity;
        }
    }

    private void PassAway()
    {
        Destroy(gameObject);
    }
}