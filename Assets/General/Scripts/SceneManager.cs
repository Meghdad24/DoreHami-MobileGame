using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    public void GoToMenuScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public void GoToFB2PlayerScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

    public void GoToRC2PlayerScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(2);
    }

    public void GoToRC3PlayerScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(3);
    }

    public void GoToRC4PlayerScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(4);
    }

    public void GoToWAM2PlayerScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(5);
    }


    public void GoToWAM3PlayerScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(6);
    }

    public void GoToWAM4PlayerScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(7);
    }

    public void GoToWAM2vs2Scene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(8);
    }

    public void GoToBB2PlayerScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(9);
    }
    
    public void GoToTF2vs2Scene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(10);
    }

    

    public static void GameOver(GameObject gameOverPanel, PlayerColor.Color winnerColor)
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        new WaitForSeconds(10);
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public static void GameOver()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
