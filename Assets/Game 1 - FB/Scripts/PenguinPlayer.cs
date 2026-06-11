using System.Collections;
using TMPro;
using UnityEngine;

public class PenguinPlayer : MonoBehaviour
{
    [SerializeField] private GameObject playerObject;
    [SerializeField] private PlayerMovement playerMovement;

    [SerializeField] private ParticleSystem dropInWaterParticle;

    public float respawnDelay = 2f;
    private Collider2D playerCollider;
    private bool isRespawning = false;
    private Vector3 startPosition;

    public AudioClip eatSound;
    public TextMeshProUGUI ScoreText;

    private int score;

    void Start()
    {
        playerCollider = GetComponent<Collider2D>();
        startPosition = transform.position;
        Debug.Log("Start position: " + startPosition);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Food")
        {
            Destroy(other.gameObject);
            AudioSource.PlayClipAtPoint(eatSound, Camera.main.transform.position);
            score++;
            ScoreText.SetText(score.ToString());
        }

        if (other.gameObject.tag == "Hole")
        {
            if (!isRespawning)
            {
                isRespawning = true;
                playerMovement.ChangeState(PlayerMovement.State.FALLING);
                StartCoroutine(Respawn());
            }
        }
    }

    IEnumerator Respawn()
    {
        playerMovement.LockJoystick = true;
        playerCollider.enabled = false;
        yield return new WaitForSeconds(0.3f);
        playerMovement.Despawn();
        yield return new WaitForSeconds(1.3f);
        // Instantiate(dropInWaterParticle, transform.position, Quaternion.identity);
        playerObject.SetActive(false);
        Debug.Log("Player model deactivated for respawn.");
        yield return new WaitForSeconds(respawnDelay);
        Debug.Log("Respawning player...");
        transform.position = startPosition;
        Debug.Log("Player respawned at: " + transform.position);
        playerObject.SetActive(true);
        playerMovement.Spawn();
        playerCollider.enabled = true;
        playerMovement.LockJoystick = false;
        Debug.Log("Player model reactivated after respawn.");
        isRespawning = false;
    }


}


