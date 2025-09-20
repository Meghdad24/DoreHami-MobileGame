using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    public void GoToMenuScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public void GoToSettingScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

    public void GoToGameListOneTowFourPlayerScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(2);
    }


    public void GoToWAM2PlayerScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(3);
    }


    public void GoToWAM3PlayerScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(4);
    }

    public void GoToWAM4PlayerScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(5);
    }

    public void GoToWAM2vs2Scene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(6);
    }

    

    public static void GameOver(GameObject gameOverPanel, PlayerColor.Color winnerColor)
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        new WaitForSeconds(10);
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
