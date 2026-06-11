using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BallAreaChecker : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;

    [SerializeField] private GameObject Ball;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.gameObject.CompareTag("CheckPoint"))
        {
            if (collision.gameObject.name.Equals("RedLine"))
            {
                AudioManagerBB.instance.ballTouchTheLapPlay();
                scoreManager.ChangeScore((int)PlayerColor.Color.RED, 1);
                RespawnBall();
            }
            else if (collision.gameObject.name.Equals("BlueLine"))
            {
                AudioManagerBB.instance.ballTouchTheLapPlay();
                scoreManager.ChangeScore((int)PlayerColor.Color.BLUE, 1);
                RespawnBall();
            }
        }
    }
    
    private void RespawnBall()
    {
        Ball.GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
        Ball.transform.position = Vector3.zero;
    }
}
