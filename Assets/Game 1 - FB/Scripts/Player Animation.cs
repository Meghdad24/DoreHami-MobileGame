using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovementObject;

    private PlayerMovement.State currentState = PlayerMovement.State.IDLE;
    [SerializeField] private Animator animator;

    [SerializeField] private TrailRenderer trailRenderer;

    [SerializeField] private AudioSource StepsAuido;

    // Update is called once per frame
    void Update()
    {
        PlayerMovement.State newState = playerMovementObject.GetState();
        if (newState != currentState)
        {
            UpdateAnimation();
        }
    }


    public void UpdateAnimation()
    {
        switch (playerMovementObject.GetState())
        {
            case PlayerMovement.State.IDLE:
                currentState = PlayerMovement.State.IDLE;
                StepsAuido.Pause();
                animator.SetBool("canGliding", false);
                trailRenderer.emitting = false;
                break;
            case PlayerMovement.State.RUNNING:
                currentState = PlayerMovement.State.RUNNING;
                trailRenderer.emitting = false;
                StepsAuido.Play();
                animator.SetBool("canGliding", false);
                if (!animator.GetBool("isStart"))
                    animator.SetBool("isStart", true);
                break;
            case PlayerMovement.State.GLIDING:
                StepsAuido.Pause();
                currentState = PlayerMovement.State.GLIDING;
                animator.SetBool("canGliding", true);
                trailRenderer.emitting = true;
                break;
            case PlayerMovement.State.FALLING:
                StepsAuido.Pause();
                currentState = PlayerMovement.State.FALLING;
                animator.SetBool("canGliding", false);
                animator.SetBool("isFalling", true);
                trailRenderer.emitting = false;
                break;
        }
    }


}
