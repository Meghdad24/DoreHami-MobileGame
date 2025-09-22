using UnityEngine;

public class CarMovementController : MonoBehaviour
{
    [SerializeField] private float forwardAcceleration = 5f;
    [SerializeField] private float steerSpeed = 10f;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float driftFactor = 0.95f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetInput(Vector2 input)
    {
        Vector2 directionOfJoystick = input.normalized;
        float magnitudeOfJoystick = input.magnitude;

        ApplyForwardForce(magnitudeOfJoystick);
        ApplySteeringForce(directionOfJoystick, magnitudeOfJoystick);
        ApplyDrift();
        LimitSpeed();
    }

    private void ApplyForwardForce(float magnitudeOfJoystick)
    {
        Vector2 forwardVector = transform.up;
        rb.AddForce(forwardVector * forwardAcceleration * magnitudeOfJoystick * Time.fixedDeltaTime);
    }

    private void ApplySteeringForce(Vector2 directionOfJoystick, float magnitudeOfJoystick)
    {
        if (magnitudeOfJoystick > 0.1f)
        {
            float targetAngle = Mathf.Atan2(directionOfJoystick.y, directionOfJoystick.x) * Mathf.Rad2Deg - 90;
            float angleDifference = Mathf.DeltaAngle(transform.eulerAngles.z, targetAngle);
            rb.angularVelocity = angleDifference * steerSpeed;
        }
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
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    public float GetSpeed() { return rb.linearVelocity.magnitude; }
    public float GetMaxSpeed() { return maxSpeed; }
}
