using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    [SerializeField] private Animator buttonAnimation;

    //[SerializeField] private float rotationLimit = 40;
    //[SerializeField] private float rotationSpeed = 15;

    private bool isLocked = false;
    private bool isClicked = false;
    //private bool isPressed = false;

    //void FixedUpdate()
    //{
    //    float targetRotate = isClicked ? rotationLimit : 0f;

    //    // Rotate the cube by converting the angles into a quaternion.
    //    Quaternion target = Quaternion.Euler(targetRotate, 0, gameObject.transform.rotation.z);

    //    // Dampen towards the target rotation
    //    transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * rotationSpeed);
    //}

    public void OnPointerDown(PointerEventData pointerEventData)
    {
        isClicked = true;
        buttonAnimation.SetBool("isClicked", true);
    }

    public void OnPointerUp(PointerEventData pointerEventData)
    {
        buttonAnimation.SetBool("isClicked", false);
    }

    public void LockButton()
    {
        isLocked = true;
        buttonAnimation.SetBool("Blocked", true);
    }

    public void UnlockButton()
    {
        isLocked = false;
        buttonAnimation.SetBool("Blocked", false);
    }

    public bool IsClicked()
    {
        if (isLocked)
        {
            isClicked = false;
            return false;
        }
        if (isClicked)
        {
            isClicked = false;
            return true;
        }

        return false;
    }

}
