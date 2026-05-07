using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class WheelParticleHandler : MonoBehaviour
{
    [SerializeField] private float brakingEmissionRate = 30f;
    [SerializeField] private float driftEmissionMultiplier = 2f;
    [SerializeField] private float emissionResponseSpeed = 5f;

    private float particleEmissionRate;

    private CarController carController;
    private ParticleSystem.EmissionModule particleSystemEmissionModule;

    private void Awake()
    {
        carController = GetComponentInParent<CarController>();

        ParticleSystem particleSystemSmoke = GetComponent<ParticleSystem>();

        particleSystemEmissionModule = particleSystemSmoke.emission;

        particleSystemEmissionModule.rateOverTime = 0f;
    }

    private void Update()
    {
        float targetEmissionRate = 0f;

        if (carController != null && carController.IsTireScreeching(out float laterVelocity, out bool isBreaking))
        {
            if (isBreaking)
                targetEmissionRate = brakingEmissionRate;
            else
                targetEmissionRate = Mathf.Abs(laterVelocity) * driftEmissionMultiplier;
        }

        particleEmissionRate = Mathf.Lerp(particleEmissionRate, targetEmissionRate, Time.deltaTime * emissionResponseSpeed);
        particleSystemEmissionModule.rateOverTime = particleEmissionRate;
    }

    private void OnValidate()
    {
        brakingEmissionRate = Mathf.Max(0f, brakingEmissionRate);
        driftEmissionMultiplier = Mathf.Max(0f, driftEmissionMultiplier);
        emissionResponseSpeed = Mathf.Max(0.1f, emissionResponseSpeed);
    }
}
