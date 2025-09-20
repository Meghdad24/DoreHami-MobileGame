using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{

    [SerializeField] private List<TextMeshProUGUI> TextMeshProUGUIs = new List<TextMeshProUGUI>();

    [SerializeField] private List<Player> playerList = new List<Player>();

    [SerializeField] private int maxScore;

    public void ChangeScore(int playerNumber, int value)
    {
        playerNumber--;
        ChangeScoreOfSpeceficPlayer(playerNumber, value);
        UpdateSpeceficTxtMesh(playerNumber);
        if (playerList[playerNumber].GetScore() >= maxScore)
            StartCoroutine(FinishGame(playerNumber));
    }

    private void ChangeScoreOfSpeceficPlayer(int playerNumber, int value)
    {
        playerList[playerNumber].ChangeScore(value);
    }

    private void UpdateSpeceficTxtMesh(int playerNumber)
    {
        TextMeshProUGUIs[playerNumber].SetText(playerList[playerNumber].GetScore().ToString()); 
    }

    public void UpdateAllTxtMesh()
    {
        for (int playerNumber = 1; playerNumber <= TextMeshProUGUIs.Count; playerNumber++)
        {
            TextMeshProUGUIs[playerNumber].SetText(playerList[playerNumber].GetScore().ToString());
        }
    }

    IEnumerator FinishGame(int playerNumber)
    {
        Debug.Log($"Player {playerNumber} Win!!");
        yield return new WaitForSeconds(3);
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

}