using UnityEngine;

public class CarInputHandler : MonoBehaviour
{
    private CarController carController;

    private Vector2 inputVector;

    private void Awake()
    {
        carController = GetComponent<CarController>();
    }

    // Update is called once per frame
    void Update()
    {
        inputVector = Vector2.zero;

        inputVector.x = Input.GetAxis("Horizontal");
        inputVector.y = Input.GetAxis("Vertical");


        carController.SetInputVector(inputVector);
    }
}
