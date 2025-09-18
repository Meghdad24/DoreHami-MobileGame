using UnityEngine;

public class CheckPointGate : MonoBehaviour
{
    public int checkpointNumber;
    public bool isFinishLine = false;

    private LapManager lapManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PenguinPlayer"))
        {
            lapManager = other.gameObject.GetComponent<LapManager>();
            Debug.Log($"Entered player to CP {checkpointNumber}!");
            if (lapManager != null)
            {
                lapManager.CheckpointPassed(checkpointNumber, isFinishLine);
            }
        }
    }
}