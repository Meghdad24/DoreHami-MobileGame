using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    [SerializeField] private Animator buttonAnimation;

    //[SerializeField] private float rotationLimit = 40;
    //[SerializeField] private float rotationSpeed = 15;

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
        //isPressed = true;
        isClicked = true;
        buttonAnimation.SetBool("isClicked", true);
    }

    public void OnPointerUp(PointerEventData pointerEventData)
    {
        //isPressed = false;
        buttonAnimation.SetBool("isClicked", false);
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

}
