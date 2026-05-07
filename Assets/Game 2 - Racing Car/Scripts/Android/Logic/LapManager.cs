using TMPro;
using UnityEngine;

public class LapManager : MonoBehaviour
{
    [SerializeField] private WinnerHandler winnerHandler;
    [SerializeField, Min(1)] private int totalLaps = 3;
    [SerializeField] private PlayerColor.Color playerColor;
    [SerializeField] private TextMeshProUGUI lapScore;

    private int currentLap;
    private int nextCheckpoint = 1;
    private bool raceFinished;

    private void Awake()
    {
        totalLaps = Mathf.Max(1, totalLaps);
        UpdateLapScoreUI();
    }

    public void CheckpointPassed(int checkpointNumber, bool isFinishLine)
    {
        if (raceFinished || checkpointNumber != nextCheckpoint)
        {
            return;
        }

        if (!isFinishLine)
        {
            nextCheckpoint++;
            return;
        }

        currentLap = Mathf.Min(currentLap + 1, totalLaps);
        nextCheckpoint = 1;
        UpdateLapScoreUI();

        if (currentLap >= totalLaps)
        {
            raceFinished = true;

            if (winnerHandler != null)
            {
                StartCoroutine(winnerHandler.WinTimeLineCoroutine((int)playerColor - 1));
            }
            else
            {
                Debug.LogWarning($"WinnerHandler is missing on player {playerColor}.", this);
            }
        }
    }

    private void UpdateLapScoreUI()
    {
        if (lapScore != null)
        {
            lapScore.SetText(currentLap.ToString());
        }
    }
}
