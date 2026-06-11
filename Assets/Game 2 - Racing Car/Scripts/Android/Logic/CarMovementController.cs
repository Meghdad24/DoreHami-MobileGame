using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CarMovementController : MonoBehaviour
{
    [SerializeField] private float forwardAcceleration = 60f;
    [SerializeField] private float steerSpeed = 5f;
    [SerializeField] private float maxSpeed = 3f;
    [SerializeField, Range(0f, 1f)] private float driftFactor = 0.95f;
    [SerializeField, Range(0f, 1f)] private float steerDeadZone = 0.5f;

    [SerializeField] private AudioManagerRC audioManagerRC;

    private Rigidbody2D rb;
    private Vector2 inputVector;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Vector2 directionOfJoystick = inputVector.normalized;
        float magnitudeOfJoystick = Mathf.Clamp01(inputVector.magnitude);

        ApplyForwardForce(magnitudeOfJoystick);
        ApplySteeringForce(directionOfJoystick, magnitudeOfJoystick);
        ApplyDrift();
        LimitSpeed();
    }

    public void SetInput(Vector2 input)
    {
        inputVector = Vector2.ClampMagnitude(input, 1f);
    }

    private void ApplyForwardForce(float magnitudeOfJoystick)
    {
        if (magnitudeOfJoystick <= 0f)
        {
            return;
        }

        Vector2 forwardVector = transform.up;
        rb.AddForce(forwardVector * forwardAcceleration * magnitudeOfJoystick, ForceMode2D.Force);
    }

    private void ApplySteeringForce(Vector2 directionOfJoystick, float magnitudeOfJoystick)
    {
        if (magnitudeOfJoystick > steerDeadZone)
        {
            float targetAngle = Mathf.Atan2(directionOfJoystick.y, directionOfJoystick.x) * Mathf.Rad2Deg - 90f;
            float angleDifference = Mathf.DeltaAngle(transform.eulerAngles.z, targetAngle);
            rb.angularVelocity = angleDifference * steerSpeed;
            return;
        }

        rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, 0f, Time.fixedDeltaTime * steerSpeed);
    }

    private void ApplyDrift()
    {
        Vector2 forwardVector = transform.up;
        Vector2 rightVector = transform.right;
        Vector2 driftVelocity = rightVector * Vector2.Dot(rightVector, rb.linearVelocity) * driftFactor;
        rb.linearVelocity = forwardVector * Vector2.Dot(forwardVector, rb.linearVelocity) + driftVelocity;
    }

    private void LimitSpeed()
    {
        if (rb.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    private void OnValidate()
    {
        forwardAcceleration = Mathf.Max(0f, forwardAcceleration);
        steerSpeed = Mathf.Max(0f, steerSpeed);
        maxSpeed = Mathf.Max(0.1f, maxSpeed);
        driftFactor = Mathf.Clamp01(driftFactor);
        steerDeadZone = Mathf.Clamp01(steerDeadZone);
    }

    public float GetSpeed() { return rb.linearVelocity.magnitude; }
    public float GetMaxSpeed() { return maxSpeed; }

    void OnCollisionEnter2D(Collision2D collision)
    {
        audioManagerRC.playHitAudio();
    }
}
