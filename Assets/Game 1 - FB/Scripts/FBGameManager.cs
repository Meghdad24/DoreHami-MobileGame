using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class FBGameManager : MonoBehaviour
{
    [SerializeField] private WinnerHandler winnerHandler;
    [SerializeField] private TextMeshProUGUI player1Score;
    [SerializeField] private TextMeshProUGUI player2Score;

    [SerializeField] private List<TextMeshProUGUI> playerScores = new List<TextMeshProUGUI>();


    [SerializeField] private FishSpawner fishSpawner;
    [SerializeField] private int number;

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
        for (int i = 0; i < number; i++)
        {
            if (int.Parse(playerScores[i].text) >= maxScore && !isGameFinished)
            {
                isGameFinished = true;
                StartCoroutine(winnerHandler.WinTimeLineCoroutine(i));
            }
        }
        
    }
}