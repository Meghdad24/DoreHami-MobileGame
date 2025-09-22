using UnityEngine;
using UISwitcher;

[System.Serializable]
public class PlayerHandSetting : MonoBehaviour
{
    [SerializeField] private UISwitcher.UISwitcher switcher;
    [SerializeField] private string playerPrefKey;

    public void Init()
    {
        if (switcher == null) return;

        switcher.isOn = PlayerPrefs.GetInt(playerPrefKey, 0) == 1;

        switcher.onValueChanged.AddListener((bool value) =>
        {
            PlayerPrefs.SetInt(playerPrefKey, value ? 1 : 0);
        });
    }

    public bool IsLeftHanded()
    {
        return switcher != null && switcher.isOn;
    }
}
