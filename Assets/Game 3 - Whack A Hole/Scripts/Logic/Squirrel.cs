using System.Collections;
using UnityEngine;

public class Squirrel : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite getHitSprite;
    [SerializeField] private PlayerColor.Color playerColor;
    [SerializeField] private Animator animator;

    private bool isHit = false;

    private void Awake()
    {
        if (spriteRenderer != null) spriteRenderer.sprite = normalSprite;
    }

    public PlayerColor.Color Color => playerColor;

    public bool GetIsHitted() => isHit;

    public void GetHit() => Hit();

    public void Hit()
    {
        Debug.Log($"Hit Method {playerColor}");
        if (isHit) return;
        if (spriteRenderer != null && getHitSprite != null)
            spriteRenderer.sprite = getHitSprite;
        isHit = true;
    }

    public void PassAway()
    {
        StartCoroutine(DespawnAfter(0.3f));
    }

    public IEnumerator DespawnAfter(float delay)
    {
        if (animator != null) animator.SetBool("despawn", true);
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }
}
