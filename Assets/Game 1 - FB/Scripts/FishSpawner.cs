using System.Collections;
using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    [Header("Fish Spawning Settings")]
    public GameObject fishPrefab;
    public float duration = 0.9f;
    public float minXLength = 0.5f;
    public float maxXLength = 2.0f;
    public float minYLength = 0.5f;
    public float maxYLength = 2.0f;
    public float minInterval = 0.8f;
    public float maxInterval = 1.6f;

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
            float randomInterval = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(randomInterval);
        }
    }

    private IEnumerator SpawnOne()
    {
        if (fishPrefab == null) yield break;

        float zDepth = Mathf.Abs(cam.transform.position.z);
        Vector2 start = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, zDepth));

        float signX = Random.value > 0.5f ? 1f : -1f;
        float absDx = Random.Range(minXLength, maxXLength);
        float dx = signX * absDx;

        float signY = Random.value > 0.5f ? 1f : -1f;
        float absDy = Random.Range(minYLength, maxYLength);
        float dy = signY * absDy;

        Vector2 end = start + new Vector2(dx, dy);


        GameObject fishInstance = Instantiate(fishPrefab, start, Quaternion.identity);
        var col = fishInstance.GetComponent<Collider2D>();
        if (col) col.enabled = false;

        Vector2 prev = start;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.0001f, duration);
            float k = 1 - (1 - t) * (1 - t);
            Vector2 pos = Vector2.Lerp(start, end, k);
            fishInstance.transform.position = pos;

            Vector2 vel = pos - prev;
            if (vel.sqrMagnitude > 0.00001f) fishInstance.transform.up = vel;
            prev = pos;
            yield return null;
        }
        if (col) col.enabled = true;
    }
}