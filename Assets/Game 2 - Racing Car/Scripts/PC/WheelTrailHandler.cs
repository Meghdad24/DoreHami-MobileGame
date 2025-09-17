using UnityEngine;

public class WheelTrailHandler : MonoBehaviour
{
    CarController carController;
    TrailRenderer trailRenderer;

    private void Awake()
    {
        carController = GetComponentInParent<CarController>();

        trailRenderer = GetComponent<TrailRenderer>();

        trailRenderer.emitting = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (carController.IsTireScreeching(out float laterVelocity, out bool isBreaking)) 
            trailRenderer.emitting = true;
        else
            trailRenderer.emitting = false;
    }
}
