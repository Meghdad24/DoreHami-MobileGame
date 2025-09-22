using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FBGameManager : MonoBehaviour
{
    [SerializeField] private WinnerHandler winnerHandler;
    [SerializeField] private TextMeshProUGUI player1Score;
    [SerializeField] private TextMeshProUGUI player2Score;
    [SerializeField] private FishSpawner fishSpawner;

    [SerializeField] private int maxScore = 10;
    [SerializeField] private bool isGameFinished = false;

    private void Start()
    {
        if (fishSpawner != null)
        {
            fishSpawner.StartSpawning();
        }
        else
        {
            Debug.LogError("Fish Spawner not assigned to FBGameManager.");
        }
    }

    private void Update()
    {
        if (int.Parse(player1Score.text) >= maxScore && !isGameFinished)
        {
            isGameFinished = true;
            StartCoroutine(winnerHandler.WinTimeLineCoroutine(0));
        } else if (int.Parse(player2Score.text) >= maxScore && !isGameFinished)
        {
            isGameFinished = true;
            StartCoroutine(winnerHandler.WinTimeLineCoroutine(1));
        }
    }
}