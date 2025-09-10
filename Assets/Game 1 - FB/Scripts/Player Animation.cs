using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovementObject;
    [SerializeField] private Animator animator;

    // Update is called once per frame
    void Update()
    {
        switch (playerMovementObject.GetState())
        {
            case "IDLE":
                animator.SetBool("canGliding", false);
                break;
            case "RUNNING":
                animator.SetBool("canGliding", false);
                if (!animator.GetBool("isStart"))
                {
                    animator.SetBool("isStart", true);
                }
                break;
            case "GLIDING":
                animator.SetBool("canGliding", true);
                break;
        }
    }


}
