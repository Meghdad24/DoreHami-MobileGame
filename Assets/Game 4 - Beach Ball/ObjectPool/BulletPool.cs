using UnityEngine;
using UnityEngine.Pool;

public class BulletPool : MonoBehaviour
{
    //[SerializeField] private Transform shootingPoint;
    //[SerializeField] private Bullet bulletPrefab;
    //private ObjectPool<Bullet> weaponBulletPool;

    //void Start()
    //{
    //    weaponBulletPool = new ObjectPool<Bullet>(CreateFunc, ActionOnGet, ActionOnRelease, ActionOnDestroy);
    //}

    //private Bullet   CreateFunc()
    //{
    //    Bullet bullet = Instantiate(bulletPrefab, shootingPoint.position, Quaternion.identity);
    //    bullet.Configure(this);
    //    return bullet;
    //}

    //private void ActionOnGet(Bullet bullet)
    //{
    //    bullet.Reload();
    //    bullet.transform.position = shootingPoint.position;
    //    bullet.gameObject.SetActive(true);
    //}

    //private void ActionOnRelease(Bullet bullet)
    //{
    //    bullet.gameObject.SetActive(false);
    //}

    //private void ActionOnDestroy(Bullet bullet)
    //{
    //    Destroy(bullet.gameObject);
    //}

    //public void ReleaseBullet(Bullet weaponBullet)
    //{
    //    weaponBulletPool.Release(weaponBullet);
    //}
}
