using System.Collections;
using JetBrains.Annotations;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class CountDownUIHandler : MonoBehaviour
{
    [SerializeField] private Text countdownText;

    [SerializeField] private string finalText;
    
    [SerializeField]  private  AudioSource countdownAudio;

    [SerializeField] private int startDelay = 7;
    private int countdownCount = 3;

    private void Awake()
    {
        countdownText.text = "";
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(CountdownTimeLine());
    }

    IEnumerator CountdownTimeLine()
    {
        yield return new WaitForSeconds(startDelay);
        if (countdownAudio  !=  null)
            countdownAudio.Play();
 
        for (int i = countdownCount; i > 0; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSeconds(1);
        }

        countdownText.text = finalText;

        yield return new WaitForSeconds(1);

        gameObject.SetActive(false);
    }
}
