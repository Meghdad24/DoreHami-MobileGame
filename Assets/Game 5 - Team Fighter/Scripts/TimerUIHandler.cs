using System.Collections;
using TMPro;
using UnityEngine;

public class TimerUIHandler : MonoBehaviour
{

    [SerializeField] GameManagerTF gameManagerTF;

    [SerializeField] private TextMeshProUGUI timerText1;
    [SerializeField] private TextMeshProUGUI timerText2;
    [SerializeField] private int minuteCount = 2;
    [SerializeField] private int SecondCount = 0;
    private int minuteCounter;
    private int secondCounter;
    [SerializeField] private float startDelay = 11;

    private void Awake()
    {
        minuteCounter = minuteCount;
        secondCounter = SecondCount;
    }

    void Start()
    {
        StartCoroutine(TimerCouroutine());
    }

    IEnumerator TimerCouroutine()
    {
        yield return new WaitForSeconds(startDelay);
        while (minuteCounter > 0 || secondCounter > 0)
        {
            if (secondCounter == 0)
            {
                secondCounter = 59;
                minuteCounter--;
            }
            else if (secondCounter > 0)
            {
                secondCounter--;
            }

            if (minuteCounter == 0 && secondCounter == 30)
            {
                timerText1.color = Color.red;
                timerText2.color = Color.red;
            }

            if (secondCounter > 9)
            {
                timerText1.text = $"0{minuteCounter}:{secondCounter}";
                timerText2.text = $"0{minuteCounter}:{secondCounter}";
            }
            else if (secondCounter <= 9)
            {
                timerText1.text = $"0{minuteCounter}:0{secondCounter}";
                timerText2.text = $"0{minuteCounter}:0{secondCounter}";
            }

            yield return new WaitForSeconds(1);
        }
        Debug.Log("Start FinishCoro");
        StartCoroutine(gameManagerTF.TimerFinishCoroutine());
    }
}
