using UnityEngine;

[RequireComponent(typeof(TrailRenderer))]
public class WheelTrailHandler : MonoBehaviour
{
    private CarController carController;
    private TrailRenderer trailRenderer;

    private void Awake()
    {
        carController = GetComponentInParent<CarController>();

        trailRenderer = GetComponent<TrailRenderer>();

        trailRenderer.emitting = false;
    }

    private void Update()
    {
        bool shouldEmit = false;
        if (carController != null)
        {
            shouldEmit = carController.IsTireScreeching(out _, out _);
        }

        trailRenderer.emitting = shouldEmit;
    }
}
