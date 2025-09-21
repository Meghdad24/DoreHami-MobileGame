using System.Collections;
using UnityEngine;

public class FighterAnimationHandler : MonoBehaviour
{
    [SerializeField] private Animator fighterAnimator;

    public IEnumerator FighterRightPunch()
    {
        fighterAnimator.SetBool("RightPunch", true);
        yield return new WaitForSeconds(1);
        fighterAnimator.SetBool("RightPunch", false);
    }

    public IEnumerator FighterLeftPunch()
    {
        fighterAnimator.SetBool("LeftPunch", true);
        yield return new WaitForSeconds(1);
        fighterAnimator.SetBool("LeftPunch", false);
    }
}
