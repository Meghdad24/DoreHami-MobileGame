using UnityEngine;

public class DuckRotator : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 100f; // degrees per second
    private Vector3 rotationAxis = Vector3.forward; // default = Z axis (2D)

    void Update()
    {
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);
    }
}
