using UnityEngine;

public class HitDetection : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private int scorePerPunch = 1;

    private void Start()
    {
        if (InputManagerWM.Instance != null)
            InputManagerWM.Instance.OnHit += HandleHit;
    }

    private void OnDisable()
    {
        if (InputManagerWM.Instance != null)
            InputManagerWM.Instance.OnHit -= HandleHit;
    }

    private void HandleHit(Vector2 pos, GameObject obj)
    {
        Debug.Log("Handle Hit");
        if (!obj.CompareTag("Enemy")) return;

        var s = obj.GetComponent<Squirrel>();
        if (s == null || s.GetIsHitted()) return;

        s.GetHit();


        switch (s.Color)
        {
            case PlayerColor.Color.BLUE:
                scoreManager.ChangeScore((int)PlayerColor.Color.BLUE, scorePerPunch);
                break;
            case PlayerColor.Color.RED:
                scoreManager.ChangeScore((int)PlayerColor.Color.RED, scorePerPunch);
                break;
            case PlayerColor.Color.YELLOW:
                scoreManager.ChangeScore((int)PlayerColor.Color.YELLOW, scorePerPunch);
                break;
            case PlayerColor.Color.GREEN:
                scoreManager.ChangeScore((int)PlayerColor.Color.GREEN, scorePerPunch);
                break;
        }

    }
}
