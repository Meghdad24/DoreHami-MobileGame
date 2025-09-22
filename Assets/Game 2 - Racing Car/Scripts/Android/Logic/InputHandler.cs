using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public FixedJoystick joystick;
    public CarMovementController carController;

    private Vector2 joystickDirection;

    private void Update()
    {
        joystickDirection = new Vector2(joystick.Horizontal, joystick.Vertical);
    }

    private void FixedUpdate()
    {
        carController.SetInput(joystickDirection);
    }
}
