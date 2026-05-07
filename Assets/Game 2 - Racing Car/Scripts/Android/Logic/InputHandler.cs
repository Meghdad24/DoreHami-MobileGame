using UnityEngine;

public class InputHandler : MonoBehaviour
{
    [SerializeField] private FixedJoystick joystick;
    [SerializeField] private CarMovementController carController;

    private void Awake()
    {
        if (carController == null)
        {
            carController = GetComponent<CarMovementController>();
        }
    }

    private void Update()
    {
        if (carController == null)
        {
            return;
        }

        if (joystick == null)
        {
            carController.SetInput(Vector2.zero);
            return;
        }

        Vector2 joystickDirection = new Vector2(joystick.Horizontal, joystick.Vertical);
        carController.SetInput(joystickDirection);
    }
}
