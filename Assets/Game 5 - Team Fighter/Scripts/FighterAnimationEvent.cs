using UnityEngine;

public class FighterAnimationEvent : MonoBehaviour
{

    public void PlayFighter1PunchSound()
    {
        AudioMangerTF.instance.Fighter1SuccessPunch();
    }

    public void PlayFighter2PunchSound()
    {
        AudioMangerTF.instance.Fighter2SuccessPunch();
    }
}
