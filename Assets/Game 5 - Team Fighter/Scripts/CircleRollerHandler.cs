using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class CircleRollerHandler : MonoBehaviour
{
    [Header("Cursor Settings")]
    public RectTransform cursor; // The line that grows from center
    public float minScale = 0.1f; // Minimum scale (at center)
    public float maxScale = 1.0f; // Maximum scale (touching outer circle)
    public float speed = 1.5f; // Speed of pulsing

    [Header("Success Zone Settings")]
    public float successMinScale = 0.75f; // Minimum successful scale
    public float successMaxScale = 0.85f; // Maximum successful scale

    [Header("Input Settings")]
    public KeyCode inputKey = KeyCode.Space;

    private float t = 0f;
    private bool expanding = true;

    public bool showGizmos = true;

    void Update()
    {
        // Update t for interpolation
        t += (expanding ? 1 : -1) * speed * Time.deltaTime;

        if (t >= 1f)
        {
            t = 1f;
            expanding = false;
        }
        else if (t <= 0f)
        {
            t = 0f;
            expanding = true;
        }

        // Calculate eased scale
        float currentScale = Mathf.Lerp(minScale, maxScale, Mathf.SmoothStep(0f, 1f, t));

        // Update cursor scale uniformly (maintaining circular proportion)
        cursor.localScale = new Vector3(currentScale, currentScale, 1f);

        // Input check
        if (Input.GetKeyDown(inputKey))
        {
            CheckSuccess(currentScale);
        }
    }

    void CheckSuccess(float currentScale)
    {
        if (currentScale >= successMinScale && currentScale <= successMaxScale)
        {
            Debug.Log("✔ Success! Inside the success zone");
        }
        else
        {
            Debug.Log("❌ Missed! Outside the success zone");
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
