using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManagerBB : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource shotBulletSound;
    [SerializeField] private AudioSource bulletHitWallSound;
    [SerializeField] private AudioSource bulletHitBallSound;
    [SerializeField] private AudioSource ballTouchTheLapSound;


    public static AudioManagerBB instance;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }



    public void shotBulletPlay()
    {
        if (shotBulletSound != null)
        {
            shotBulletSound.Play();
        }
    }

    public void bulletHitWallPlay()
    {
        if (bulletHitWallSound != null)
        {
            bulletHitWallSound.Play();
        }
    }

    public void bulletHitBallPlay()
    {
        if (bulletHitBallSound != null)
        {
            bulletHitBallSound.Play();
        }
    }


    public void ballTouchTheLapPlay()
    {
        if (ballTouchTheLapSound != null)
        {
            ballTouchTheLapSound.Play();
        }
    }

}
