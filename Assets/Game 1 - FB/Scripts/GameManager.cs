using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Transform spawnPoint;
    
    public GameObject fish;
    public float duration = 0.9f;     // time to reach target
    public float arcHeight = 2.0f;    // how high the arc bulges
    public float interval = 1.2f;     // auto spawn every X seconds
    public float padding = 0.7f;


    Camera cam;
    public TextMeshProUGUI player1Score;
    public TextMeshProUGUI player2Score;

    void Start()
    {
        cam = Camera.main;
        StartCoroutine(Loop());
    }

    System.Collections.IEnumerator Loop()
    {
        while (true)
        {
            yield return SpawnOne();
            yield return new WaitForSeconds(interval);
        }
    }

    System.Collections.IEnumerator SpawnOne()
    {
        if (!fish) yield break;

        float zDepth = Mathf.Abs(cam.transform.position.z);
        Vector2 start = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, zDepth));

        float vx = Random.Range(padding, 1f - padding);
        float vy = Random.Range(padding, 1f - padding);
        Vector2 end = cam.ViewportToWorldPoint(new Vector3(vx, vy, zDepth));

        Vector2 dir = (end - start).normalized;
        Vector2 normal = new Vector2(-dir.y, dir.x);

        // Spawn and disable this instance's collider
        GameObject fishInstance = Instantiate(fish, start, Quaternion.identity);
        var col = fishInstance.GetComponent<Collider2D>();   // works for Box/Circle/Edge, etc.
        if (col) col.enabled = false;

        Vector2 prev = start;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.0001f, duration);
            float k = t * t * (3f - 2f * t);
            Vector2 pos = Vector2.Lerp(start, end, k) + normal * arcHeight * (4f * k * (1f - k));
            fishInstance.transform.position = pos;

            Vector2 vel = pos - prev;
            if (vel.sqrMagnitude > 0.00001f) fishInstance.transform.up = vel;
            prev = pos;
            yield return null;
        }

        if (col) col.enabled = true; // re-enable AFTER the arc
    }


    private void Update()
    {
        if (int.Parse(player1Score.text) >= 30 || int.Parse(player2Score.text) >= 30)
        {
            SceneManager.LoadScene(1);
        }
    }
}

