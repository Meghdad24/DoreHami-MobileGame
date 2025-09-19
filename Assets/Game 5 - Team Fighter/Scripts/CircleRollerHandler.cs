using System;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class CircleRollerHandler : RollerHandler
{

    [Header("Cursor Scaling Settings")]
    [SerializeField] private RectTransform cursor; // The line that grows from center
    [SerializeField] private float minScale = 0.1f; // Minimum scale (at center)
    [SerializeField] private float maxScale = 1.0f; // Maximum scale (touching outer circle)
    [SerializeField] private float speed = 1.5f; // Speed of pulsing
    [SerializeField] private float currentScale;

    [Header("Success Zone Settings")]
    [SerializeField] private float successMinScale = 0.75f; // Minimum successful scale
    [SerializeField] private float successMaxScale = 0.85f; // Maximum successful scale

    [SerializeField] private bool showGizmos = true;

    private void Start()
    {
        StartCoroutine(CursorMover());
    }

    public override IEnumerator CursorMover()
    {
        float t = 0f;
        float direction = 1f;

        while (true)
        {
            t += direction * speed * Time.deltaTime;

            if (t > 1f || t < 0f)
            {
                direction *= -1;
                t = Mathf.Clamp(t, 0f, 1f);
            }

            currentScale = Mathf.SmoothStep(minScale, maxScale, t);
            cursor.localScale = new Vector3(currentScale, currentScale, 1f);

            yield return null;
        }
    }

    public override bool CheckInsideZone()
    {
        if (currentScale >= successMinScale && currentScale <= successMaxScale)
        {
            Debug.Log("✔ Success! Inside the success zone");
            return true;
        }
        else
        {
            Debug.Log("❌ Missed! Outside the success zone");
            return false;
        }
    }

    void OnDrawGizmos()
    {
        if (cursor == null || !showGizmos) return;

        // Get the world position of the cursor's center
        Vector3 center = cursor.position;

        // Get the cursor's actual world size after scaling
        float currentRadius = cursor.lossyScale.x * cursor.rect.width * 0.5f;

        // Calculate the success zone radii based on the current radius
        float minRadius = currentRadius * (successMinScale / maxScale);
        float maxRadius = currentRadius * (successMaxScale / maxScale);

        // Draw the Gizmos circles
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
        Gizmos.DrawWireSphere(center, minRadius);

        Gizmos.color = new Color(0f, 1f, 0f, 0.6f);
        Gizmos.DrawWireSphere(center, maxRadius);
    }
}
