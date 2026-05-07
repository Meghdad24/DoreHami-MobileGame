using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CheckPointGate : MonoBehaviour
{
    [Min(1)] public int checkpointNumber = 1;
    public bool isFinishLine = false;

    private void OnValidate()
    {
        checkpointNumber = Mathf.Max(1, checkpointNumber);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (other.TryGetComponent(out LapManager lapManager))
        {
            lapManager.CheckpointPassed(checkpointNumber, isFinishLine);
        }
    }
}
