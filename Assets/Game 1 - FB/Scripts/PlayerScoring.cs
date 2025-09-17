using TMPro;
using UnityEngine;

public class PlayerScoring : MonoBehaviour
{
    [SerializeField] private AudioClip eatSound;
    [SerializeField] private TextMeshProUGUI scoreText;

    private int score;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Food"))
        {
            Destroy(other.gameObject);
            AudioSource.PlayClipAtPoint(eatSound, Camera.main.transform.position);
            score++;
            scoreText.text = score.ToString();
        }
    }
}
