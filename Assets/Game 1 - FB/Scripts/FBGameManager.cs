using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FBGameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI player1Score;
    [SerializeField] private TextMeshProUGUI player2Score;
    [SerializeField] private FishSpawner fishSpawner;

    [SerializeField] private int maxScore = 10;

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
        if (int.Parse(player1Score.text) >= maxScore)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(1);
        } else if (int.Parse(player2Score.text) >= maxScore)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(1);
        }
    }
}