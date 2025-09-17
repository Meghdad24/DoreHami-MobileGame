using System;
using Unity.Mathematics;
using UnityEngine;

public class CarSFXHandler : MonoBehaviour
{
    public AudioSource tireScreechingAudioSource;
    public AudioSource carHitAudioSource;
    public AudioSource carEngineAudioSource;
    
    float desiredEnginePitch;
    float tireScreechingAudioPithc;

    CarController carController;

    private void Awake()
    {
        carController = GetComponentInParent<CarController>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateEngineSFX();

        UpdateTireScreechingSFX();
    }

    private void UpdateEngineSFX()
    {
        float velocityMagnitude = carController.GetVelocityMagnitude();

        float desiredEngineSFXVolume = velocityMagnitude * 0.05f;

        desiredEngineSFXVolume = Mathf.Clamp(desiredEngineSFXVolume, 0.2f, 1);

        carEngineAudioSource.volume = Mathf.Lerp(carEngineAudioSource.volume, desiredEngineSFXVolume, Time.deltaTime * 10);

        desiredEnginePitch = velocityMagnitude * 0.2f;

        desiredEnginePitch = Mathf.Clamp(desiredEnginePitch, 0.5f, 2f);

        carEngineAudioSource.pitch = Mathf.Lerp(carEngineAudioSource.pitch, desiredEnginePitch, Time.deltaTime * 1.5f);
    }

    private void UpdateTireScreechingSFX()
    {
        if (carController.IsTireScreeching(out float laterVelo, out bool isBreak))
        {
            if (isBreak)
            {
                tireScreechingAudioSource.volume = Mathf.Lerp(tireScreechingAudioSource.volume, 1.0f, Time.deltaTime * 10);
                tireScreechingAudioPithc = Mathf.Lerp(tireScreechingAudioPithc, 0.5f, Time.deltaTime * 10);
            }
            else
            {
                tireScreechingAudioSource.volume = Mathf.Abs(laterVelo) * 0.05f;
                tireScreechingAudioPithc = Mathf.Abs(laterVelo) * 0.1f;

            }
        } else
        {
            tireScreechingAudioSource.volume = Mathf.Lerp(tireScreechingAudioSource.volume, 0, Time.deltaTime * 10);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        float relativeVelocity = collision.relativeVelocity.magnitude;

        float volume = relativeVelocity * 0.1f;

        carHitAudioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
        carHitAudioSource.volume = volume;

        if (!carHitAudioSource.isPlaying)
        {
            carHitAudioSource.Play();
        }

    }
}
