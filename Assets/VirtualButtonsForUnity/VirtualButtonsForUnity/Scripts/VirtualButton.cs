using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    [SerializeField] private float rotationLimit = 40;
    [SerializeField] private float rotationSpeed = 15;


    private bool isPressed = false;
    private bool isClicked = false;

    void FixedUpdate()
    {
        float targetRotate = isClicked ? rotationLimit : 0f;

        // Rotate the cube by converting the angles into a quaternion.
        Quaternion target = Quaternion.Euler(targetRotate, 0, 0);

        // Dampen towards the target rotation
        transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * rotationSpeed);
    }

    public void OnPointerDown(PointerEventData pointerEventData)
    {
        isClicked = true;
        isPressed = true;
    }

    public void OnPointerUp(PointerEventData pointerEventData)
    {
        isPressed = false;
    }

    public bool IsClicked()
    {
        if (isClicked)
        {
            isClicked = false;
            return true;
        }

        return false;
    }

    public bool IsHeld()
    {
        return isPressed;
    }
}
