using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CarEngineSound : MonoBehaviour
{
    [SerializeField] private CarMovementController carMovementController;

    [Header("Speed Reference")]
    [SerializeField] private float minSpeed = 0f;

    [Header("Sound Settings")]
    [SerializeField] private float minPitch = 0.8f;
    [SerializeField] private float maxPitch = 2.0f;
    [SerializeField] private float minVolume = 0.5f;
    [SerializeField] private float maxVolume = 1.0f;

    private AudioSource engineAudio;

    private void Awake()
    {
        engineAudio = GetComponent<AudioSource>();
        if (carMovementController == null)
        {
            carMovementController = GetComponentInParent<CarMovementController>();
        }

        engineAudio.loop = true;
        engineAudio.playOnAwake = true;
    }

    private void Update()
    {
        if (engineAudio == null || carMovementController == null)
        {
            return;
        }

        UpdateEngineSound();
    }

    private void OnValidate()
    {
        minSpeed = Mathf.Max(0f, minSpeed);
        maxPitch = Mathf.Max(minPitch, maxPitch);
        maxVolume = Mathf.Max(minVolume, maxVolume);
    }

    public void UpdateEngineSound()
    {
        float maxSpeed = Mathf.Max(minSpeed + 0.01f, carMovementController.GetMaxSpeed());
        float speedFactor = Mathf.InverseLerp(minSpeed, maxSpeed, carMovementController.GetSpeed());

        engineAudio.pitch = Mathf.Lerp(minPitch, maxPitch, speedFactor);
        engineAudio.volume = Mathf.Lerp(minVolume, maxVolume, speedFactor);
    }
}
