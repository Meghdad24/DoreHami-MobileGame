using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CarController : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float driftFactor = 0.95f;
    [SerializeField] private float accelerationFactor = 30f;
    [SerializeField] private float turnFactor = 3.5f;
    [SerializeField] private float maxSpeed = 15f;
    [SerializeField, Range(0f, 1f)] private float reverseSpeedMultiplier = 0.5f;

    private float accelerationInput;
    private float steeringInput;

    private float rotationAngle;
    private float forwardVelocity;

    private Rigidbody2D carRigidBody2D;

    private void Awake()
    {
        carRigidBody2D = GetComponent<Rigidbody2D>();
        rotationAngle = carRigidBody2D.rotation;
    }

    private void FixedUpdate()
    {
        ApplyEngineForce();
        ApplySteering();
        KillOrthogonalVelocity();
    }

    private void ApplyEngineForce()
    {
        forwardVelocity = Vector2.Dot(transform.up, carRigidBody2D.linearVelocity);

        if (forwardVelocity > maxSpeed && accelerationInput > 0f)
            return;

        float maxReverseSpeed = -maxSpeed * reverseSpeedMultiplier;
        if (forwardVelocity < maxReverseSpeed && accelerationInput < 0f)
            return;

        if (carRigidBody2D.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed && accelerationInput > 0f)
            return;

        if (Mathf.Approximately(accelerationInput, 0f))
            carRigidBody2D.linearDamping = Mathf.Lerp(carRigidBody2D.linearDamping, 3.0f, Time.fixedDeltaTime * 3f);
        else
            carRigidBody2D.linearDamping = 0f;

        Vector2 engineForceVector = transform.up * accelerationInput * accelerationFactor;

        carRigidBody2D.AddForce(engineForceVector, ForceMode2D.Force);
    }

    private void ApplySteering()
    {
        float minSpeedBeforeAllowTurningFactor = carRigidBody2D.linearVelocity.magnitude / 8f;
        minSpeedBeforeAllowTurningFactor = Mathf.Clamp01(minSpeedBeforeAllowTurningFactor);


        rotationAngle -= steeringInput * turnFactor * minSpeedBeforeAllowTurningFactor;

        carRigidBody2D.MoveRotation(rotationAngle);
    }

    private void KillOrthogonalVelocity()
    {
        Vector2 forwardVelocity = Vector2.Dot(carRigidBody2D.linearVelocity, transform.up) * transform.up;
        Vector2 sideVelocity = Vector2.Dot(carRigidBody2D.linearVelocity, transform.right) * transform.right;

        carRigidBody2D.linearVelocity = forwardVelocity + sideVelocity * driftFactor;
    }

    public void SetInputVector(Vector2 inputVector)
    {
        Vector2 clampedInput = Vector2.ClampMagnitude(inputVector, 1f);
        steeringInput = clampedInput.x;
        accelerationInput = clampedInput.y;
    }

    private float GetLateralVelocity()
    {
        return Vector2.Dot(transform.right, carRigidBody2D.linearVelocity);
    }

    public float GetVelocityMagnitude()
    {
        return carRigidBody2D.linearVelocity.magnitude;
    }

    public bool IsTireScreeching(out float laterVelocity, out bool isBreaking)
    {
        laterVelocity = GetLateralVelocity();
        isBreaking = accelerationInput < 0f && forwardVelocity > 0f;

        if (isBreaking)
        {
            return true;
        }

        return Mathf.Abs(laterVelocity) > 4.0f;
    }

    private void OnValidate()
    {
        driftFactor = Mathf.Clamp01(driftFactor);
        accelerationFactor = Mathf.Max(0f, accelerationFactor);
        turnFactor = Mathf.Max(0f, turnFactor);
        maxSpeed = Mathf.Max(0.1f, maxSpeed);
        reverseSpeedMultiplier = Mathf.Clamp01(reverseSpeedMultiplier);
    }
}
