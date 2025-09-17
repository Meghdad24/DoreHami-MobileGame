using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneFunction : MonoBehaviour
{
    public void GoToGameMenuScene()
    {
        SceneManager.LoadScene(1);
    }

    public void GoToSettingScene()
    {
        SceneManager.LoadScene(2);
    }

    public void GoToMenuScene()
    {
        SceneManager.LoadScene(0);
    }

    public void GoToFrozenBreaks()
    {
        SceneManager.LoadScene(3);
    }

    public void GoToRacingCar()
    {
        SceneManager.LoadScene(4);
    }
}
