using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinnerHandler : MonoBehaviour
{
    [SerializeField] private List<Transform> spawnPointList = new List<Transform>();
    [SerializeField] private GameObject winPariclePrefab;
    [SerializeField] private AudioSource winAudioSource;

    private bool isFinishGame = false;

    private void Awake()
    {
        winAudioSource.playOnAwake = false;
        winAudioSource.loop = false;
        winAudioSource.volume = 1.0f;
    }

    private void Start()
    {
        //For Debug Position
        //foreach (Transform t in spawnPointList)
        //{
        //    Instantiate(winPariclePrefab, t);
        //}
    }

    public IEnumerator WinTimeLineCoroutine(int winnerIndex)
    {
        if (!isFinishGame)
        {
            isFinishGame = true;
            winAudioSource.Play();
            Instantiate(winPariclePrefab, spawnPointList[winnerIndex]);
            yield return new WaitForSeconds(2);
            SceneManager.GameOver();
        }
    }
}
