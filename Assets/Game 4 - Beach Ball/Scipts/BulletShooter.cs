using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BulletShooter : MonoBehaviour
{
    [Header("Shoot Area Handler")]
    [SerializeField] ShootAreaHandler shootAreaHandler;

    [Header("Vector & Firing")]
    [SerializeField] private Transform startOfVector;
    [SerializeField] private Transform endOfVector;
    [SerializeField] private float shootForce;
    [SerializeField] private float fireRate = 0.5f;

    [Header("Input")]
    [SerializeField] private VirtualButton shootButton;

    [Header("State")]
    [SerializeField] private bool isShooting = false;

    [Header("Prefabs")]
    [SerializeField] private GameObject bulletPrefab;

    private bool objectOK = true;


    private void Start()
    {
        shootAreaHandler = GetComponent<ShootAreaHandler>();

        ObjectChecking();
    }

    private bool ObjectChecking()
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning("Bullet Prefab is not assigned!");
            objectOK = false;
            return false;
        }

        if (shootAreaHandler == null)
        {
            Debug.LogWarning("The ShoorAreaHandler was not found!");
            objectOK = false;
            return false;
        }

        return true;
    }

    void Update()
    {
        if (shootButton.IsClicked() && shootAreaHandler.CanShooting() && !isShooting && objectOK)
            StartCoroutine(Shoot());
    }

    IEnumerator Shoot()
    {
        isShooting = true;
        shootAreaHandler.shoot();

        Vector3 shootDirection = (endOfVector.position - startOfVector.position).normalized;

        GameObject bullet = Instantiate(bulletPrefab, startOfVector.position, Quaternion.identity);
        AudioManagerBB.instance.shotBulletPlay();
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null) rb.AddForce(shootDirection * shootForce, ForceMode2D.Impulse);
        else Debug.LogWarning("Bullet Prefab does not have a rigidbody2D component!");

        yield return new WaitForSeconds(fireRate);

        isShooting = false;
    }
}