using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public enum State
    {
        IDLE,
        RUNNING,
        GLIDING,
        FALLING
    };

    private bool lockJoystick = false;

    public bool LockJoystick
    {
        get { return lockJoystick; }
        set { lockJoystick = value; }
    }

    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private float trailPauseDelay = 1f;

    [Header("Movement Settings")]
    [Tooltip("Movement speed in units per second")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float glidingSpeed;

    [Tooltip("Joystick input reference")]
    [SerializeField] private FixedJoystick joystick;

    public bool isSpawned = false;
    private Rigidbody2D rb;

    [SerializeField] private State state;
    private Vector2 last2DVelocity;

    private Vector2 input;

    public int upsideFactor = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        state = State.IDLE;
        input = new Vector2(joystick.Horizontal, joystick.Vertical);
    }

    void Start()
    {
        Spawn();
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

    public void Spawn()
    {
        state = State.IDLE;
        isSpawned = true;
        transform.up = Vector2.up * upsideFactor;
        rb.linearDamping = 2f;
    }

    public void Despawn()
    {
        isSpawned = false;
        rb.linearVelocity = Vector2.zero;
    }

    private void movementState()
    {
        if (isSpawned)
        {
            if (!LockJoystick)
            {
                input.x = joystick.Horizontal;
                input.y = joystick.Vertical;
            } else
            {
                input = Vector2.zero;
            }
            if ((input.magnitude == 0f) && state.Equals(State.RUNNING))
            {
                state = State.GLIDING;
                rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
                rb.linearVelocity = last2DVelocity * glidingSpeed;
                rb.linearDamping = 0.0f;
            }
            else if (input.magnitude > 0f)
            {
                state = State.RUNNING;
                transform.up = input;
                rb.linearVelocity = transform.up * moveSpeed;
                rb.linearDamping = 2f;
            }
        }
    }

    public State GetState()
    {
        return state;
    }

    public void ChangeState(State newState)
    {
        state = newState;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        // if (!col.collider.CompareTag("Wall")) return;

        if (!state.Equals(State.GLIDING)) return;

        trailRenderer.emitting = false;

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

        StartCoroutine(TrailStartWithDelay());
    }


    IEnumerator TrailStartWithDelay()
    {
        yield return new WaitForSeconds(trailPauseDelay);
        trailRenderer.emitting = true;
    }
}
