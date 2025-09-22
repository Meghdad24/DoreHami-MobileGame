using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LapManager : MonoBehaviour
{
    [SerializeField] private WinnerHandler winnerHandler;

    [SerializeField] private int totalLaps = 3;
    [SerializeField] private PlayerColor.Color playerColor;
    private int currentLap = 0;
    private int nextCheckpoint = 1;
    [SerializeField] private TextMeshProUGUI lapScore;

    private void Awake()
    {
        lapScore.SetText(currentLap.ToString());
    }

    public void CheckpointPassed(int checkpointNumber, bool isFinishLine)
    {
        if (checkpointNumber == nextCheckpoint)
        {
            if (isFinishLine)
            {
                currentLap++;
                lapScore.SetText(currentLap.ToString());
                nextCheckpoint = 1;
                Debug.Log("Lap " + currentLap + $" completed for player {playerColor}.");

                if (currentLap >= totalLaps)
                {
                    Debug.Log($"Player {playerColor} Win!!");
                    StartCoroutine(winnerHandler.WinTimeLineCoroutine((int)playerColor - 1));
                }
            }
            else
            {
                nextCheckpoint++;
            }
        }
    }
}