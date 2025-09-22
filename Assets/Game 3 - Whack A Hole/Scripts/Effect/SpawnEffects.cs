using System.Collections;
using UnityEngine;

public class SpawnEffects : MonoBehaviour
{
    [SerializeField] private GameObject spawnParticlePrefab;
    [SerializeField] private AudioSource spawnAudioSoure;
    [SerializeField] private float fallbackLifetime = 1f;

    public IEnumerator SpawnEffect(Vector2 position)
    {
        if (spawnParticlePrefab == null)
            yield break;

        GameObject effect = Instantiate(spawnParticlePrefab, position, Quaternion.identity);

        if (spawnAudioSoure != null) spawnAudioSoure.Play();

        float lifetime = fallbackLifetime;
        var ps = effect.GetComponentInChildren<ParticleSystem>();
        if (ps != null)
        {
            var main = ps.main;
            lifetime = main.duration + main.startLifetime.constantMax;
        }

        yield return new WaitForSeconds(lifetime);
        Destroy(effect);
    }
}
