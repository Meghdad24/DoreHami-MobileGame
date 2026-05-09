using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioMangerTF : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource BGM;
    [SerializeField] private AudioSource victoryDrumAudioSource;
    [SerializeField] private AudioSource finalBellRingAudioSource;
    [SerializeField] private AudioSource knockOutAudioSource;

    [Header("Audio Sources (FihterOne SFXs)")]
    [SerializeField] private AudioSource successPunchAudioSourceFighter1;

    [Header("Audio Sources (FihterTwo SFXs)")]
    [SerializeField] private AudioSource successPunchAudioSourceFighter2;

    [SerializeField] private AudioSource gaurdPunchAudioSourceFighter;


    public static AudioMangerTF instance;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

 
    public void Fighter1SuccessPunch()
    {
        if (successPunchAudioSourceFighter1 != null)
        {
            successPunchAudioSourceFighter1.Play();
        }
    }

    public void FighterGaurdPunch()
    {
        if (gaurdPunchAudioSourceFighter != null)
        {
            gaurdPunchAudioSourceFighter.Play();
        }
    }

    public void Fighter2SuccessPunch()
    {
        if (successPunchAudioSourceFighter2 != null)
        {
            successPunchAudioSourceFighter2.Play();
        }
    }


    public void VictoryDrumPlay()
    {
        if (victoryDrumAudioSource != null)
        {
            victoryDrumAudioSource.Play();
        }
    }

    public void FinalBellRingPlay()
    {
        if (finalBellRingAudioSource != null)
        {
            finalBellRingAudioSource.Play();
        }
    }

    public void KnockOutPlay()
    {
        if (knockOutAudioSource != null)
        {
            knockOutAudioSource.Play();
        }
    }


    public IEnumerator FadeOutAndStopBGM(float fadeDuration)
    {
        if (BGM == null || !BGM.isPlaying)
            yield break;

        float startVolume = BGM.volume;
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            BGM.volume = Mathf.Lerp(startVolume, 0f, time / fadeDuration);
            yield return null;
        }

        BGM.Stop();
        BGM.volume = startVolume;
    }
}
