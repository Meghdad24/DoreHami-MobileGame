using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI scorePlayer1Text;
    [SerializeField] TextMeshProUGUI scorePlayer2Text;

    private int scorePlayer1 = 0;
    private int scorePlayer2 = 0;
    [SerializeField] private int maxScore;

    private void Start()
    {
        scorePlayer1 = 0;
        scorePlayer2 = 0;
        UpdateTexts();
    }

    public void IncreaseScore(int index)
    {
        switch (index) {
            case 1:
                IncreaseScoreP1();
                break;
            case 2:
                IncreaseScoreP2();
                break;
            case 3:
                break;
            case 4:
                break;
            default:
                UpdateTexts();
                break;
        }
        
    }

    private void IncreaseScoreP1()
    {
        scorePlayer1++;
        scorePlayer1Text.SetText(scorePlayer1.ToString());
        if (scorePlayer1 >= maxScore)
            StartCoroutine(FinishGame(1));
    }

    IEnumerator FinishGame(int playerNumber)
    {
        Debug.Log($"Player{playerNumber} Win!!");
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(0);
    }

    private void IncreaseScoreP2()
    {
        scorePlayer2++;
        scorePlayer2Text.SetText(scorePlayer2.ToString());
        if (scorePlayer2 >= maxScore)
            StartCoroutine(FinishGame(2));
    }

    private void UpdateTexts()
    {
        scorePlayer1Text.SetText(scorePlayer1.ToString());
        scorePlayer2Text.SetText(scorePlayer2.ToString());
    }
}
