using UnityEngine;

public class DuckRotator : MonoBehaviour
{
    public float rotationSpeed = 100f; // degrees per second
    public Vector3 rotationAxis = Vector3.forward; // default = Z axis (2D)

    void Update()
    {
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);
    }
}
