using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BallAreaChecker : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI player1ScoreText;
    [SerializeField] private TextMeshProUGUI player2ScoreText;

    private int scorePlayer1 = 0;
    private int scorePlayer2 = 0;

    [SerializeField] private GameObject Ball;


    private void FixedUpdate()
    {
        if (scorePlayer1 >= 3 || scorePlayer2 >= 3)
            SceneManager.LoadScene(0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.gameObject.CompareTag("CheckPoint"))
        {
            if (collision.gameObject.name.Equals("RedLine"))
            {
                scorePlayer1++;
                player1ScoreText.SetText(scorePlayer1.ToString());
                RespawnBall();
            }
            else if (collision.gameObject.name.Equals("BlueLine"))
            {
                scorePlayer2++;
                player2ScoreText.SetText(scorePlayer2.ToString());
                RespawnBall();
            }
        }
    }
    
    private void RespawnBall()
    {
        Ball.transform.position = Vector3.zero;
    }
}
