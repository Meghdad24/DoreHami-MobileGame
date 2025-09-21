using System.Collections.Generic;
using UnityEngine;

public class AudioManger : MonoBehaviour
{
    private enum AudioType
    {
        SUCCESS_PUNCH,
        MISS_PUNCH,
        OUCH
    }

    [SerializeField] private AudioSource BGM;
    [SerializeField] private List<AudioSource> Fighter1SFXs = new List<AudioSource>();
    [SerializeField] private List<AudioSource> Fighter2SFXs = new List<AudioSource>();

    public AudioManger Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    private void Start()
    {
        if (BGM != null)
            BGM.Play();
    }

    public void Fighter1MissPunch()
    {
        var a = Fighter1SFXs[0];
        if (a != null) a.Play();
    }

    public void Fighter2MissPunch()
    {
        var a = Fighter2SFXs[0];
        if (a != null) a.Play();
    }

    public void Fighter1SuccessPunch()
    {
        var a = Fighter1SFXs[1];
        if (a != null) a.Play();
    }

    public void Fighter2SuccessPunch()
    {
        var a = Fighter2SFXs[1];
        if (a != null) a.Play();
    }

    public void Fighter1GetHit()
    {
        var a = Fighter1SFXs[2];
        if (a != null) a.Play();
    }

    public void Fighter2GetHit()
    {
        var a = Fighter2SFXs[2];
        if (a != null) a.Play();
    }

}
