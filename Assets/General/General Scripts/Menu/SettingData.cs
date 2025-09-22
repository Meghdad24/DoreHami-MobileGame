using UnityEngine;
using UnityEngine.UI;
using UISwitcher;

public class SettingData : MonoBehaviour
{
    public static SettingData Instance;

    [Header("UI Elements")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider qualitySlider;
    [SerializeField] private Slider fpsSlider;
    [SerializeField] private PlayerHandSetting redPlayerHand;
    [SerializeField] private PlayerHandSetting bluePlayerHand;

    [Header("Defaults")]
    [SerializeField] private int defaultFPS = 60;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        volumeSlider.value = AudioListener.volume;
        volumeSlider.onValueChanged.AddListener(SetVolume);

        qualitySlider.wholeNumbers = true;
        qualitySlider.minValue = 0;
        qualitySlider.maxValue = QualitySettings.names.Length - 1;
        qualitySlider.value = QualitySettings.GetQualityLevel();
        qualitySlider.onValueChanged.AddListener(SetQuality);

        fpsSlider.value = Application.targetFrameRate > 0 ? Application.targetFrameRate : defaultFPS;
        fpsSlider.onValueChanged.AddListener(SetFPS);

        redPlayerHand.Init();
        bluePlayerHand.Init();
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
    }

    public void SetQuality(float index)
    {
        int level = Mathf.RoundToInt(index);
        QualitySettings.SetQualityLevel(level, true);
    }

    public void SetFPS(float fps)
    {
        Application.targetFrameRate = Mathf.RoundToInt(fps);
    }

    public bool IsRedPlayerLeftHand()
    {
        return redPlayerHand.IsLeftHanded();
    }

    public bool IsBluePlayerLeftHand()
    {
        return bluePlayerHand.IsLeftHanded();
    }
}
