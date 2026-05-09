using UnityEngine;

public class FighterAnimationEvent : MonoBehaviour
{

    [SerializeField] private Animator playerAnimator;


    public void PlayFighter1PunchSound()
    {
        if(playerAnimator.GetBool("Gaurding"))
        {
            AudioMangerTF.instance.FighterGaurdPunch();
        } else {
            AudioMangerTF.instance.Fighter1SuccessPunch();
        }
    }

    public void PlayFighter2PunchSound()
    {
        if(playerAnimator.GetBool("Gaurding"))
        {
            AudioMangerTF.instance.FighterGaurdPunch();
        } else {
            AudioMangerTF.instance.Fighter2SuccessPunch();
        }
    }
}
