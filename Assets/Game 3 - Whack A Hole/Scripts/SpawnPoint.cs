using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public bool isOccupied = false;

    public void SetOccupied(bool state)
    {
        isOccupied = state;
        gameObject.SetActive(!state);
    }
}
