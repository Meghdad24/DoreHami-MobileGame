using UnityEngine;
using UnityEngine.UI;

public class RectSuccessZoneHandler : MonoBehaviour
{
    [SerializeField] private RectTransform ownRectTransform;
    [SerializeField] private float widthUnit;
    [SerializeField] private float maxHeight = 300f;
    public void IncreaseWidth()
    {
        Vector2 sizeDelta = ownRectTransform.sizeDelta;
        sizeDelta.y = Mathf.Min(maxHeight, sizeDelta.y + widthUnit);
        ownRectTransform.sizeDelta = sizeDelta;
    }

    public void DecreaseWidth()
    {
        Vector2 sizeDelta = ownRectTransform.sizeDelta;
        sizeDelta.y = Mathf.Max(0, sizeDelta.y - widthUnit);
        ownRectTransform.sizeDelta = sizeDelta;
    }
}
