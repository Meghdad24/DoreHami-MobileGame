using UnityEngine;

public class CarController : MonoBehaviour
{
    public float driftFactor = 0.95f;
    public float accelerationFactor = 30f;     
    public float turnFactor = 3.5f;
    public float maxSpeed = 15f;

    private float accelerationInput = 0;
    private float steeringInput = 0;

    private float rotationAngle = 0;
    private float forwardVelocity;

    private Rigidbody2D carRigidBody2D;


    private void Awake()
    {
        carRigidBody2D = GetComponent<Rigidbody2D>();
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

        if (forwardVelocity > maxSpeed && accelerationInput > 0)
            return;

        if (forwardVelocity < -maxSpeed * 0.5 && accelerationInput < 0)
            return;

        if (carRigidBody2D.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed && accelerationInput > 0)
            return;


        if (accelerationInput == 0)
            carRigidBody2D.linearDamping = Mathf.Lerp(carRigidBody2D.linearDamping, 3.0f, Time.fixedDeltaTime * 3);
        else
            carRigidBody2D.linearDamping = 0;

        Vector2 engineForceVector = transform.up * accelerationInput * accelerationFactor;

        carRigidBody2D.AddForce(engineForceVector, ForceMode2D.Force);
    }

    private void ApplySteering()
    {
        float minSpeedBeforeAllowTurningFactor = (carRigidBody2D.linearVelocity.magnitude / 8);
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
        steeringInput = inputVector.x;
        accelerationInput = inputVector.y;
    }

    float GetLaterVelocity()
    {
        return Vector2.Dot(transform.right, carRigidBody2D.linearVelocity);
    }

    public float GetVelocityMagnitude()
    {
        return carRigidBody2D.linearVelocity.magnitude;
    }

    public bool IsTireScreeching(out float laterVelocity, out bool isBreaking)
    {
        laterVelocity = GetLaterVelocity();
        isBreaking = false;

        if (accelerationInput < 0 && forwardVelocity > 0)
        {
            isBreaking = true;
            return true;
        }

        if (Mathf.Abs(GetLaterVelocity()) > 4.0f)
            return true;

        return false;
    }
}
