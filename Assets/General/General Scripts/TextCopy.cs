using UnityEngine;
using TMPro;

public class TextCopy : MonoBehaviour
{
    [SerializeField] private TMP_Text sourceText;
    private TMP_Text targetText;

    private void Awake()
    {
        targetText = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        if (sourceText != null && targetText != null)
        {
            if (targetText.text != sourceText.text)
                targetText.text = sourceText.text;
        }
    }
}
