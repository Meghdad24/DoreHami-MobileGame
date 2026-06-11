using UnityEngine;

public class PenguinAnimationEvent : MonoBehaviour
{

    [SerializeField] private Animator playerAnimator;

    [SerializeField] AudioSource screamSound;
    [SerializeField] AudioSource fallInWaterSound;


    public void FallInWaterSound()
    {
        fallInWaterSound.Play();
    }

    public void FallScreamSound()
    {
        screamSound.Play();
    }
}
