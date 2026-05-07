using UnityEngine;

public class CarSFXHandler : MonoBehaviour
{
    [SerializeField] private AudioSource tireScreechingAudioSource;
    [SerializeField] private AudioSource carHitAudioSource;
    [SerializeField] private AudioSource carEngineAudioSource;

    private CarController carController;

    private void Awake()
    {
        carController = GetComponentInParent<CarController>();
    }

    private void Update()
    {
        if (carController == null)
        {
            return;
        }

        UpdateEngineSFX();

        UpdateTireScreechingSFX();
    }

    private void UpdateEngineSFX()
    {
        if (carEngineAudioSource == null)
        {
            return;
        }

        float velocityMagnitude = carController.GetVelocityMagnitude();

        float desiredEngineSFXVolume = Mathf.Clamp(velocityMagnitude * 0.05f, 0.2f, 1f);
        float desiredEnginePitch = Mathf.Clamp(velocityMagnitude * 0.2f, 0.5f, 2f);

        carEngineAudioSource.volume = Mathf.Lerp(carEngineAudioSource.volume, desiredEngineSFXVolume, Time.deltaTime * 10f);
        carEngineAudioSource.pitch = Mathf.Lerp(carEngineAudioSource.pitch, desiredEnginePitch, Time.deltaTime * 1.5f);
    }

    private void UpdateTireScreechingSFX()
    {
        if (tireScreechingAudioSource == null)
        {
            return;
        }

        float targetVolume = 0f;
        float targetPitch = 0.8f;

        if (carController.IsTireScreeching(out float laterVelo, out bool isBreak))
        {
            if (isBreak)
            {
                targetVolume = 1f;
                targetPitch = 0.5f;
            }
            else
            {
                float absLaterVelo = Mathf.Abs(laterVelo);
                targetVolume = Mathf.Clamp01(absLaterVelo * 0.05f);
                targetPitch = Mathf.Clamp(absLaterVelo * 0.1f, 0.5f, 2f);
            }
        }

        tireScreechingAudioSource.volume = Mathf.Lerp(tireScreechingAudioSource.volume, targetVolume, Time.deltaTime * 10f);
        tireScreechingAudioSource.pitch = Mathf.Lerp(tireScreechingAudioSource.pitch, targetPitch, Time.deltaTime * 10f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (carHitAudioSource == null)
        {
            return;
        }

        float relativeVelocity = collision.relativeVelocity.magnitude;
        if (relativeVelocity <= 0.1f)
        {
            return;
        }

        float volume = Mathf.Clamp01(relativeVelocity * 0.1f);

        carHitAudioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
        carHitAudioSource.volume = volume;

        if (!carHitAudioSource.isPlaying)
        {
            carHitAudioSource.Play();
        }

    }
}
