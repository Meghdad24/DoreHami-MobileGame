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

    [SerializeField] private color playerColor;

    private bool isHiited = false;

    private void Awake()
    {
        spriteRenderer.sprite = normalSprite;
    }

    public string GetColor()
    {
        return playerColor.ToString();
    }

    public void GetHit()
    {
        spriteRenderer.sprite = getHitSprite;
        isHiited = true;
    }

    public bool GetIsHitted()
    {
        return isHiited; 
    }
}
