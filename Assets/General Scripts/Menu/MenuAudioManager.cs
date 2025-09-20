using UnityEngine;
using System.Collections;

public class MenuAudioManager : MonoBehaviour
{
    public static MenuAudioManager Instance;

    private Coroutine backgroundAudioCoroutine;

    [Header("UI Sounds")]
    [SerializeField] private AudioSource backorundAudioSource;
    [SerializeField] private AudioSource buttonClickAudioSource;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            AudioSource[] audioSources = GetComponentsInChildren<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayMusic(backorundAudioSource.clip);
    }

    public void PlayMusic(AudioClip clip, bool useFadeIn = true, float fadeDuration = 1f, bool loop = true)
    {
        if (backorundAudioSource.clip == clip && backorundAudioSource.isPlaying)
            return;

        backorundAudioSource.clip = clip;
        backorundAudioSource.loop = loop;

        if (backgroundAudioCoroutine != null) StopCoroutine(backgroundAudioCoroutine);

        if (useFadeIn)
        {
            backorundAudioSource.volume = 0f;
            backorundAudioSource.Play();
            backgroundAudioCoroutine = StartCoroutine(Fade(backorundAudioSource, 1f, fadeDuration));
        }
        else
        {
            backorundAudioSource.volume = 1f;
            backorundAudioSource.Play();
        }
    }

    public void StopMusic(float fadeDuration = 1f)
    {
        if (!backorundAudioSource.isPlaying) return;

        if (backgroundAudioCoroutine != null) StopCoroutine(backgroundAudioCoroutine);
        backgroundAudioCoroutine = StartCoroutine(Fade(backorundAudioSource, 0f, fadeDuration));
    }

    public IEnumerator Fade(AudioSource source, float targetVolume, float duration)
    {
        if (source == null) yield break;

        float startVolume = source.volume;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, targetVolume, t / duration);
            yield return null;
        }

        source.volume = targetVolume;
    }

    public void PlayButtonClickSound()
    {
        if (buttonClickAudioSource.clip == null) return;
        buttonClickAudioSource.Play();
    }

}

