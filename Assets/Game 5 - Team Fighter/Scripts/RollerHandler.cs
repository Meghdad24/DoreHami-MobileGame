using System.Collections;
using System;
using UnityEngine;

public abstract class RollerHandler : MonoBehaviour
{
    public abstract bool CheckInsideZone();

    public abstract IEnumerator CursorMover();

    public void TryRollAction(Action onSuccess, Action onFail)
    {
        if (CheckInsideZone())
            onSuccess?.Invoke();
        else
            onFail?.Invoke();
    }
}
