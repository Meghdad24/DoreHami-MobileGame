using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    public static void GoToMenuScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public static void GoToGameListScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

    public static void GoToSettingScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(2);
    }

    public static void GoToFrozenBreaks()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(3);
    }

    public static void GoToRacingCar()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(4);
    }
}
