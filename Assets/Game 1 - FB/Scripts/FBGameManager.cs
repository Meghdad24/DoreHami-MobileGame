using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FBGameManager : MonoBehaviour
{
    public TextMeshProUGUI player1Score;
    public TextMeshProUGUI player2Score;
    public FishSpawner fishSpawner; // New reference to the spawner script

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
        if (int.Parse(player1Score.text) >= 15 || int.Parse(player2Score.text) >= 15)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(1);
        }
    }
}