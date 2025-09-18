using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LapManager : MonoBehaviour
{
    public enum Player
    {
        P1, P2, P3, P4
    }


    public int totalLaps = 3;
    public Player playerNumber;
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
                Debug.Log("Lap " + currentLap + $" completed for player {playerNumber}.");

                if (currentLap >= totalLaps)
                {
                    Debug.Log($"PenguinPlayer {playerNumber} Win!!");
                    Invoke("BackToMenu", 1f);
                }
            }
            else
            {
                nextCheckpoint++;
            }
        }
    }

    public void BackToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}