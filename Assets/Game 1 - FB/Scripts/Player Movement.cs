using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    enum State
    {
        IDLE,
        RUNNING,
        GLIDING
    };

    [Header("Movement Settings")]
    [Tooltip("Movement speed in units per second")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float glidingSpeed;

    [Tooltip("Joystick input reference")]
    [SerializeField] private FixedJoystick joystick;

    private Rigidbody2D rb;

    private State state;
    private bool isStart;
    private Vector2 last2DVelocity;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        state = State.IDLE;
    }

    // Update is called once per frame
    void Update()
    {
        movementState();
        if (last2DVelocity != rb.linearVelocity)
        {
            last2DVelocity = rb.linearVelocity;
        }
    }

    private void movementState()
    {
        Vector2 input = new Vector2(joystick.Horizontal, joystick.Vertical);

        if ((input.magnitude == 0f) && !isStart)
        {
            state = State.IDLE;
        }
        else if ((input.magnitude == 0f) && isStart && !state.Equals(State.GLIDING))
        {
            state = State.GLIDING;
            rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
            rb.linearVelocity = last2DVelocity * glidingSpeed;
        }
        else if (input.magnitude > 0f)
        {
            state = State.RUNNING;
            isStart = true;
            rb.constraints &= ~RigidbodyConstraints2D.FreezeRotation;
            transform.up = input;
            rb.linearVelocity = input * moveSpeed;
        }
    }

    public string GetState()
    {
        return state.ToString();
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (!col.collider.CompareTag("Wall")) return;

        if (!state.Equals(State.GLIDING)) return;

        // contact normal from first hit
        Vector2 n = col.GetContact(0).normal;

        float speed = last2DVelocity.magnitude;
        if (speed < 0.001f) return;

        // reflect and keep (or scale) the speed
        Vector2 r = Vector2.Reflect(last2DVelocity.normalized, n) * speed;

        rb.linearVelocity = r;

        // rotate the penguin to face the new direction
        if (r.sqrMagnitude > 0.0001f)
            transform.up = r;
    }
}
