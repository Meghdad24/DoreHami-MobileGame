using System.Collections;
using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    [Header("Fish Spawning Settings")]
    public GameObject fishPrefab;
    public float duration = 0.9f;
    public float arcHeight = 2.0f;
    public float interval = 1.2f;
    public float padding = 0.7f;

    private Camera cam;

    public void StartSpawning()
    {
        cam = Camera.main;
        StartCoroutine(Loop());
    }

    private IEnumerator Loop()
    {
        while (true)
        {
            yield return StartCoroutine(SpawnOne());
            yield return new WaitForSeconds(interval);
        }
    }

    private IEnumerator SpawnOne()
    {
        if (fishPrefab == null) yield break;

        float zDepth = Mathf.Abs(cam.transform.position.z);
        Vector2 start = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, zDepth));

        float vx = Random.Range(padding, 1f - padding);
        float vy = Random.Range(padding, 1f - padding);
        Vector2 end = cam.ViewportToWorldPoint(new Vector3(vx, vy, zDepth));

        Vector2 dir = (end - start).normalized;
        Vector2 normal = new Vector2(-dir.y, dir.x);

        GameObject fishInstance = Instantiate(fishPrefab, start, Quaternion.identity);
        var col = fishInstance.GetComponent<Collider2D>();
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
        if (col) col.enabled = true;
    }
}