using System.Collections;
using System.Linq;
using UnityEngine;

public class SquirrelSpawner : MonoBehaviour
{
    [SerializeField] private float redSpawnDelay = 3f;
    [SerializeField] private float blueSpawnDelay = 5f;
    [SerializeField] private float redLifeTime = 3f;
    [SerializeField] private float blueLifeTime = 3f;

    [SerializeField] private GameObject redSquirrel;
    [SerializeField] private GameObject blueSquirrel;

    private GameObject[] spawnerPoints;

    void Start()
    {
        spawnerPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");

        if (spawnerPoints.Length == 0)
        {
            Debug.LogWarning("No spawn points found with tag 'SpawnPoint'");
            return;
        }

        StartCoroutine(SpawnCycleSquirrels(redSquirrel, redSpawnDelay, redLifeTime));
        StartCoroutine(SpawnCycleSquirrels(blueSquirrel, blueSpawnDelay, blueLifeTime));
    }

    IEnumerator SpawnCycleSquirrels(GameObject prefabSquirrel, float spawnDelay, float lifeTime)
    {
        GameObject spawnedSquirrel = null;
        SpawnPoint spawnPoint = null;
        while (true)
        {
            yield return new WaitForSeconds(spawnDelay);

            SpawnSquirrel(prefabSquirrel, out spawnedSquirrel, out spawnPoint);

            if (spawnedSquirrel != null && spawnPoint != null)
            {
                yield return new WaitForSeconds(lifeTime);

                DespawnSquirrel(spawnedSquirrel, spawnPoint);
            }

        }
    }

    public SpawnPoint[] AvailableSpawnPoints()
    {
        SpawnPoint[] availableSpawns = spawnerPoints
            .Select(p => p.GetComponent<SpawnPoint>())
            .Where(sp => sp != null && !sp.isOccupied)
            .ToArray();

        return availableSpawns;
    }

    private void SpawnSquirrel(GameObject squirrelPrefab, out GameObject spawnedSquirrel, out SpawnPoint spawnPoint)
    {
        spawnedSquirrel = null;
        spawnPoint = null;

        SpawnPoint[] availableSpawnPoints = AvailableSpawnPoints();

        if (availableSpawnPoints.Length == 0)
        {
            Debug.LogWarning("No available spawn points!");
            return;
        }

        spawnPoint = availableSpawnPoints[Random.Range(0, availableSpawnPoints.Length)];
        
        spawnPoint.SetOccupied(true);
        
        Vector3 spawnPosition = spawnPoint.transform.position;

        spawnedSquirrel = Instantiate(squirrelPrefab, spawnPosition, Quaternion.identity);
    }

    private void DespawnSquirrel(GameObject squirrel, SpawnPoint point)
    {
        Destroy(squirrel);
        point.SetOccupied(false);
    }

}