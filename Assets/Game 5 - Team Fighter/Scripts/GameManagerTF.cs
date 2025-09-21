using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameManagerTF : MonoBehaviour
{
    [SerializeField] private GameObject winScreenCanvas;
    [SerializeField] private GameObject exitButtonObject;

    [SerializeField] private Text winnerText;
    [SerializeField] private Animator winTextAnimator;
    [SerializeField] private Slider fighter1HealthBar;
    [SerializeField] private Slider fighter2HealthBar;

    private void Awake()
    {
        winScreenCanvas.SetActive(false);
        exitButtonObject.SetActive(false);
    }

    public IEnumerator TimerFinishCoroutine()
    {
        AudioMangerTF.instance.FinalBellRingPlay();
        yield return new WaitForSeconds(3);
        
        if (fighter1HealthBar.value > fighter2HealthBar.value)
            winnerText.text = "Team One\nWin";
        else
            winnerText.text = "Team Two\nWin";
        
        winScreenCanvas.SetActive(true);

        AudioMangerTF.instance.VictoryDrumPlay();
        yield return new WaitForSeconds(7);

        winTextAnimator.SetBool("canAppear", true);
        yield return new WaitForSeconds(7);
        exitButtonObject.SetActive(true);
    }

    public IEnumerator HealthFinishCoroutine(string loserTeamNumber)
    {
        StartCoroutine(AudioMangerTF.instance.FadeOutAndStopBGM(5));
        AudioMangerTF.instance.KnockOutPlay();
        yield return new WaitForSeconds(3);
        string winnerTeamNumber = loserTeamNumber.Equals("Two") ? "One" : "Two";
        winnerText.text = "Team " + winnerTeamNumber + "\nWin";
        winScreenCanvas.SetActive(true);

        AudioMangerTF.instance.VictoryDrumPlay();
        yield return new WaitForSeconds(7);

        winTextAnimator.SetBool("canAppear", true);
        yield return new WaitForSeconds(7);
        exitButtonObject.SetActive(true);
    }
}
