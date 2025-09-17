using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public FixedJoystick joystick;
    public CarMovementController carController;

    private void Update()
    {
        Vector2 joystickDirection = joystick.Direction;
        carController.SetInput(joystickDirection);
    }
}