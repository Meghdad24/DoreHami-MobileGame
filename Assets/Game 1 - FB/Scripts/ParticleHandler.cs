using UnityEngine;

public class ParticleHandler : MonoBehaviour
{
    [SerializeField] private ParticleSystem eatenParticle;
    [SerializeField] private ParticleSystem jumpFromWaterParticle;

    void Start()
    {
        Instantiate(jumpFromWaterParticle, transform.position, Quaternion.identity);
    }
    void OnDestroy()
    {
        Instantiate(eatenParticle, transform.position, Quaternion.identity);
    }
}
