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
            case PlayerMovement.State.IDLE:
                animator.SetBool("canGliding", false);
                break;
            case PlayerMovement.State.RUNNING:
                animator.SetBool("canGliding", false);
                if (!animator.GetBool("isStart"))
                {
                    animator.SetBool("isStart", true);
                }
                break;
            case PlayerMovement.State.GLIDING:
                animator.SetBool("canGliding", true);
                break;
        }
    }


}
