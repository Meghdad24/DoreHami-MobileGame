using UnityEngine;
using UnityEngine.UI;

public class RectSuccessZoneHandler : MonoBehaviour
{
    [SerializeField] private RectTransform ownRectTransform;
    [SerializeField] private float widthUnit;
    [SerializeField] private VirtualButton virtualButton;

    public void IncreaseWidth()
    {
        Vector2 sizeDleta = ownRectTransform.sizeDelta;
        sizeDleta.y += widthUnit;

        ownRectTransform.sizeDelta = sizeDleta;
    }

    public void DecreaseWidth()
    {
        Vector2 sizeDleta = ownRectTransform.sizeDelta;
        sizeDleta.y -= widthUnit;

        ownRectTransform.sizeDelta = sizeDleta;
    }
}
