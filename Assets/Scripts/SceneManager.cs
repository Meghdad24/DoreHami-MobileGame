using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneFunction : MonoBehaviour
{
    public static void GoToMenuScene()
    {
        SceneManager.LoadScene(0);
    }

    public static void GoToGameListScene()
    {
        SceneManager.LoadScene(1);
    }

    public static void GoToSettingScene()
    {
        SceneManager.LoadScene(2);
    }

    public static void GoToFrozenBreaks()
    {
        SceneManager.LoadScene(3);
    }

    public static void GoToRacingCar()
    {
        SceneManager.LoadScene(4);
    }
}
