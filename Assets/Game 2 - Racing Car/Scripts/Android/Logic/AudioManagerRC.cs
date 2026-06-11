using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class AudioManagerRC : MonoBehaviour
{
    [SerializeField] private AudioSource hitObjectAudio;

    public void playHitAudio()
    {
        if(hitObjectAudio!=null)
            hitObjectAudio.Play();
    }
}
