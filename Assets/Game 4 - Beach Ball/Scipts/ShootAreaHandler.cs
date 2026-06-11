using System.Collections;
using UnityEngine;

public class ShootAreaHandler : MonoBehaviour
{
    [Header("prefab")]
    [SerializeField] private GameObject CanObject;

    [Header("State")]
    [SerializeField] private bool canShooting = true;
    [SerializeField] private bool flip = false;
    private int ammo = 1;
    [Header("Shoot Area Setting")]
    [SerializeField] private float minRotation;
    [SerializeField] private float maxRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(CanShootingHandler());
    }

    IEnumerator CanShootingHandler()
    {
        while (true)
        {
            float currentRotation = NormalizeAngle(transform.eulerAngles.z);

            bool isInRange = currentRotation >= (minRotation - 90) && currentRotation <= (maxRotation - 90);

            if (flip)
                isInRange = !isInRange;

            if (isInRange && !canShooting && ammo > 0)
            {
                canShooting = true;
                if (CanObject != null) CanObject.gameObject.SetActive(true);
            }
            else if (!isInRange && canShooting)
            {
                
                canShooting = false;
                if (CanObject != null) CanObject.gameObject.SetActive(false);
            }
            else if (!isInRange && ammo <= 0)
            {
                ammo = 1;
            }

            yield return null;
        }
    }

    public void shoot()
    {
        if (canShooting)
        {
            ammo =- 1;
            if (ammo <= 0)
            {
                canShooting = false;
                if (CanObject != null) CanObject.gameObject.SetActive(false);
            }
        }
    }
    public void setCanShooting(bool b)
    {
        canShooting = b;
        CanObject.gameObject.SetActive(b);
    }

    public bool CanShooting()
    {
        return canShooting;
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
        Vector3 minDir = Quaternion.Euler(0, 0, minRotation) * Vector3.right;
        Vector3 maxDir = Quaternion.Euler(0, 0, maxRotation) * Vector3.right;

        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, minDir * 5f);
        Gizmos.DrawRay(transform.position, maxDir * 5f);
    }
}
