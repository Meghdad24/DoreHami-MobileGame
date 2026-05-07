using UnityEngine;

[RequireComponent(typeof(CarController))]
public class CarInputHandler : MonoBehaviour
{
    [SerializeField] private string horizontalAxis = "Horizontal";
    [SerializeField] private string verticalAxis = "Vertical";

    private CarController carController;

    private void Awake()
    {
        carController = GetComponent<CarController>();
    }

    private void Update()
    {
        if (carController == null)
        {
            return;
        }

        Vector2 inputVector = new Vector2(
            Input.GetAxis(horizontalAxis),
            Input.GetAxis(verticalAxis));

        carController.SetInputVector(inputVector);
    }
}
