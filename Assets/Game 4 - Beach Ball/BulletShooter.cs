using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BulletShooter : MonoBehaviour
{
    [Header("Vector & Firing")]
    [SerializeField] private Transform startOfVector;
    [SerializeField] private Transform endOfVector;
    [SerializeField] private float fireRate = 0.5f;

    [Header("Input")]
    [SerializeField] private VirtualButton shootButton;

    [Header("State")]
    [SerializeField] private bool canShooting = true;
    [SerializeField] private bool isShooting = false;
    [SerializeField] private bool flip = false;

    [Header("Prefabs")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float minRotation;
    [SerializeField] private float maxRotation;
    [SerializeField] private GameObject CanObject;

    private void Start()
    {
        StartCoroutine(CanShootingHandler());
    }

    void Update()
    {
        if (shootButton.IsClicked() && canShooting && !isShooting)
        {
            StartCoroutine(Shoot());
        }
    }

    IEnumerator Shoot()
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning("Bullet Prefab is not assigned!");
            yield break;
        }

        isShooting = true;

        Vector3 shootDirection = (endOfVector.position - startOfVector.position).normalized;

        GameObject bullet = Instantiate(bulletPrefab, startOfVector.position, Quaternion.identity);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.AddForce(shootDirection * 10f, ForceMode2D.Impulse);
        }
        else
        {
            Debug.LogWarning("Bullet Prefab does not have a Rigidbody2D component!");
        }

        yield return new WaitForSeconds(fireRate);
        isShooting = false;
    }

    IEnumerator CanShootingHandler()
    {
        while (true)
        {
            float currentRotation = NormalizeAngle(transform.eulerAngles.z);


            bool isInRange = currentRotation >= (minRotation - 90) && currentRotation <= (maxRotation - 90);


            if (flip)
            {
                isInRange = !(currentRotation >= (minRotation - 90) && currentRotation <= (maxRotation - 90));
            }


            if (isInRange && !canShooting)
            {
                canShooting = true;
                if (CanObject != null) CanObject.gameObject.SetActive(true);
            }
            else if (!isInRange && canShooting)
            {
                canShooting = false;
                if (CanObject != null) CanObject.gameObject.SetActive(false);
            }

            yield return null;
        }
    }

    private float NormalizeAngle(float angle)
    {
        angle = angle % 360;
        if (angle > 180)
        {
            angle -= 360;
        }
        return angle;
    }

    void OnDrawGizmos()
    {
        if (startOfVector == null || endOfVector == null)
        {
            return;
        }

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(startOfVector.position, endOfVector.position);

        Vector3 minDir = Quaternion.Euler(0, 0, minRotation) * Vector3.right;
        Vector3 maxDir = Quaternion.Euler(0, 0, maxRotation) * Vector3.right;

        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, minDir * 5f);
        Gizmos.DrawRay(transform.position, maxDir * 5f);
    }
}