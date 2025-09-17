using UnityEngine;

public class RollerHandler : MonoBehaviour
{
    float timer = 0f;
    public float moveSpeed = 2f;
    public RectTransform cursorLine;
    public float rollerWidth;

    void Update()
    {
        timer += Time.deltaTime * moveSpeed;

        // Non-linear speed with sin curve
        float t = Mathf.PingPong(timer, 1f);
        float eased = Mathf.SmoothStep(0, 1, Mathf.Sin(t * Mathf.PI)); // nonlinear movement

        float position = Mathf.Lerp(-rollerWidth / 2f, rollerWidth / 2f, eased);
        cursorLine.anchoredPosition = new Vector2(cursorLine.anchoredPosition.x, position);
    }

    public RectTransform successZone;

    public bool CheckInsideZone()
    {
        float cursorY = cursorLine.anchoredPosition.y;
        float down = successZone.anchoredPosition.y - successZone.sizeDelta.y / 2f;
        float up = successZone.anchoredPosition.y + successZone.sizeDelta.y / 2f;

        if (cursorY >= down && cursorY <= up)
        {
            Debug.Log("Success! +1 Point");
            return true;
        }
        else
        {
            Debug.Log("Missed! -1 Point");
            return false;
        }
    }

}
