using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SquirrelSpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> molePrefabs = new List<GameObject>();
    [SerializeField] private List<float> spawnDelaysList = new List<float>();
    [SerializeField] private List<float> lifeTimesList = new List<float>();
    
    [SerializeField] private SpawnEffects spawnEffects;

    [SerializeField] private int timeToNextSpeed = 10;
    [SerializeField] private float speedIncreamentFactor = 0.8f;


    private GameObject[] spawnerPoints;

    void Start()
    {
        spawnerPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");

        if (spawnerPoints.Length == 0)
        {
            Debug.LogWarning("No spawn points found with tag 'SpawnPoint'");
            return;
        }

        StartCoroutine(SpawnSequence());
    }

    IEnumerator SpawnSequence()
    {
        //Level1
        for (int i = 0; i < molePrefabs.Count; i++)
        {
            StartCoroutine(SpawnCycleSquirrels(molePrefabs[i],
                spawnDelaysList[i],
                lifeTimesList[i]));
            yield return new WaitForSeconds(0.7f);
        }

        yield return new WaitForSeconds(timeToNextSpeed);
        
        //Level2
        for (int i = 0; i < spawnDelaysList.Count; i++)
        {
            StartCoroutine(SpawnCycleSquirrels(molePrefabs[i],
                spawnDelaysList[i],
                lifeTimesList[i] * speedIncreamentFactor));
            yield return new WaitForSeconds(0.7f);
        }

        yield return new WaitForSeconds(timeToNextSpeed);

        //Level3
        for (int i = 0; i < spawnDelaysList.Count; i++)
        {
            StartCoroutine(SpawnCycleSquirrels(molePrefabs[i],
                spawnDelaysList[i] * speedIncreamentFactor,
                lifeTimesList[i] * speedIncreamentFactor * speedIncreamentFactor));
            yield return new WaitForSeconds(0.7f);
        }
    }

    IEnumerator SpawnCycleSquirrels(GameObject prefabSquirrel, float spawnDelay, float lifeTime)
    {
        GameObject spawnedSquirrel = null;
        SpawnPoint spawnPoint = null;
        while (true)
        {
            yield return new WaitForSeconds(spawnDelay);

            SpawnSquirrel(prefabSquirrel, out spawnedSquirrel, out spawnPoint);

            StartCoroutine(spawnEffects.SpawnEffect((Vector2)spawnPoint.transform.position));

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
        StartCoroutine(spawnEffects.SpawnEffect((Vector2)point.transform.position));
        squirrel.GetComponent<Squirrel>().PassAway();
        point.SetOccupied(false);
    }

}