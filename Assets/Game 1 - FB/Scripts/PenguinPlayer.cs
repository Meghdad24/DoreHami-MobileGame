using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.XR;

public class PenguinPlayer : MonoBehaviour
{

    public AudioClip eatSound;

    public TextMeshProUGUI ScoreText;

    private int score;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Food")
        {
            Destroy(other.gameObject);
            AudioSource.PlayClipAtPoint(eatSound, Camera.main.transform.position);
            score++;
            ScoreText.SetText(score.ToString());
        }
    }
}


