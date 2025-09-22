using UnityEngine;

public class HitEffects : MonoBehaviour
{
    [SerializeField] private AudioSource tapScreenAudioSource;
    [SerializeField] private AudioSource punchMoleAudioSource;
    [SerializeField] private GameObject tapParticlePrefab;
    [SerializeField] private GameObject punchMoleParticlePrefab;

    private void Start()
    {
        if (InputManagerWM.Instance != null)
        {
            InputManagerWM.Instance.OnTap += OnTap;
            InputManagerWM.Instance.OnHit += OnHit;
        }
    }

    private void OnDisable()
    {
        if (InputManagerWM.Instance != null)
        {
            InputManagerWM.Instance.OnTap -= OnTap;
            InputManagerWM.Instance.OnHit -= OnHit;
        }
    }

    private void OnTap(Vector2 pos)
    {
        if (tapParticlePrefab != null)
            Destroy(Instantiate(tapParticlePrefab, pos, Quaternion.identity), 0.2f);
        if (tapScreenAudioSource != null)
            tapScreenAudioSource.Play();
    }

    private void OnHit(Vector2 pos, GameObject _)
    {
        if (punchMoleParticlePrefab != null)
            Destroy(Instantiate(punchMoleParticlePrefab, pos, Quaternion.identity), 0.2f);
        if (punchMoleAudioSource != null)
            punchMoleAudioSource.Play();
    }
}
