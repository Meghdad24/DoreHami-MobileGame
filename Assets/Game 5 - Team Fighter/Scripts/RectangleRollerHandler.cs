using System.Collections;
using UnityEngine;

public class RectangleRollerHandler : RollerHandler
{
    float timer = 0f;
    public float moveSpeed = 0.5f;

    [SerializeField] private float minSpeed = 0.1f;
    [SerializeField] private float maxSpeed = 1f;
    [SerializeField] private float speedUnit = 0.1f;
    public RectTransform cursorLine;
    public float rollerWidth;

    public RectTransform successZone;

    private void Start()
    {
        StartCoroutine(CursorMover());
    }

    public override IEnumerator CursorMover()
    {
        while (true)
        {
            timer += Time.deltaTime * moveSpeed;

            float t = Mathf.PingPong(timer, 1f);
            float eased = Mathf.SmoothStep(0, 1, Mathf.Sin(t * Mathf.PI));

            float position = Mathf.Lerp(-rollerWidth / 2f, rollerWidth / 2f, eased);
            cursorLine.anchoredPosition = new Vector2(cursorLine.anchoredPosition.x, position);

            yield return null;
        }
    }

    public void IncreaseMoveSpeed()
    {
        if(moveSpeed>=maxSpeed) {return;}
        
        moveSpeed += speedUnit;
    }

    public void DescreaseMoveSpeed()
    {
        if(moveSpeed<=minSpeed) {return;}

        moveSpeed -= speedUnit;
    }

    public override bool CheckInsideZone()
    {
        float cursorY = cursorLine.anchoredPosition.y;
        float down = successZone.anchoredPosition.y - (successZone.sizeDelta.y / 2f);
        float up = successZone.anchoredPosition.y + (successZone.sizeDelta.y / 2f);

        if (cursorY >= down && cursorY <= up)
        {
            Debug.Log("RectRoll Success!");
            return true;
        }
        else
        {
            Debug.Log("RectRoll Missed!");
            return false;
        }
    }

}
