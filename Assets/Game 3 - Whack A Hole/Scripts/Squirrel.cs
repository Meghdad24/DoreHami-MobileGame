using System.Collections;
using UnityEngine;

public class Squirrel : MonoBehaviour
{
    enum color
    {
        BLUE, RED
    }

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite getHitSprite;
    [SerializeField] private float disappearDelay;

    [SerializeField] private color playerColor;
    

    public string GetColor()
    {
        return playerColor.ToString();
    }

    IEnumerator SpawnCycle()
    {
        spriteRenderer.sprite = normalSprite;
        spriteRenderer.enabled = true;
        yield return new WaitForSeconds(disappearDelay);
        PassAway();
    }

    public void GetHit()
    {
        spriteRenderer.sprite = getHitSprite;
    }

    public void PassAway()
    {
        spriteRenderer.enabled = false;
    }
}
