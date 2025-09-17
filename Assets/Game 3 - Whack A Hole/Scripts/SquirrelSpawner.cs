using System.Collections;
using System.Linq;
using UnityEngine;

public class SquirrelSpawner : MonoBehaviour
{
    [SerializeField] private float redSpawnDelay = 3f;
    [SerializeField] private float blueSpawnDelay = 5f;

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

        StartCoroutine(SpawnRedSquirrels());
        StartCoroutine(SpawnBlueSquirrels());
    }

    IEnumerator SpawnRedSquirrels()
    {
        while (true)
        {
            yield return new WaitForSeconds(redSpawnDelay);

            SpawnSquirrel(redSquirrel);
        }
    }

    IEnumerator SpawnBlueSquirrels()
    {
        while (true)
        {
            yield return new WaitForSeconds(blueSpawnDelay);

            SpawnSquirrel(blueSquirrel);
        }
    }

    void SpawnSquirrel(GameObject squirrelPrefab)
    {
        SpawnPoint[] availableSpawns = spawnerPoints
            .Select(p => p.GetComponent<SpawnPoint>())
            .Where(sp => sp != null && !sp.isOccupied)
            .ToArray();

        if (availableSpawns.Length == 0)
        {
            Debug.LogWarning("No available spawn points!");
            return;
        }

        SpawnPoint selectedSpawn = availableSpawns[Random.Range(0, availableSpawns.Length)];
        Vector3 spawnPosition = selectedSpawn.transform.position;

        GameObject squirrel = Instantiate(squirrelPrefab, spawnPosition, Quaternion.identity);

        selectedSpawn.SetOccupied(true);

        StartCoroutine(DespawnSquirrel(squirrel, selectedSpawn, 5f));
    }

    IEnumerator DespawnSquirrel(GameObject squirrel, SpawnPoint point, float delay)
    {
        yield return new WaitForSeconds(delay);

        Destroy(squirrel);
        point.SetOccupied(false);
    }

}