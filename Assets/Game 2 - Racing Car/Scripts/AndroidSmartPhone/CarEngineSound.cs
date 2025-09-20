using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CarEngineSound : MonoBehaviour
{
    [SerializeField] private CarMovementController carMovementController;

    [Header("Car Settings")]
    [SerializeField] private float minSpeed = 0f;      
    [SerializeField] private float maxSpeed = 200f;    

    [Header("Sound Settings")]
    [SerializeField] private float minPitch = 0.8f;     
    [SerializeField] private float maxPitch = 2.0f;     
    [SerializeField] private float minVolume = 0.5f;    
    [SerializeField] private float maxVolume = 1.0f;    

    private AudioSource engineAudio;

    private void Awake()
    {
        engineAudio = GetComponent<AudioSource>();
        engineAudio.loop = true;
        engineAudio.playOnAwake = true;
    }

    private void Update()
    {
        if (engineAudio != null)
        {
            UpdateEngineSound();
        }
    }


    public void UpdateEngineSound()
    {
        float t = Mathf.InverseLerp(minSpeed, maxSpeed, carMovementController.GetSpeed());

        engineAudio.pitch = Mathf.Lerp(minPitch, maxPitch, t);
        engineAudio.volume = Mathf.Lerp(minVolume, maxVolume, t);
    }
}
