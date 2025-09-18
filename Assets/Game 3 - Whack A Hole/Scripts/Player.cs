using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private PlayerColor.Color playerColor;

    private int score = 0;

    public void ChangeScore(int value)
    {
        //score = (score + value >= 0) ? score + value : 0;
        score += value;
    }

    public int GetScore()
    {
        return score;
    }

    public PlayerColor.Color GetPlayerColor()
    {
        return playerColor;
    }

    public int GetPlayerNumberByColor()
    {
        return (int)playerColor;
    }
}
