using UnityEngine;
using Photon.Pun;
using System.IO;
using System;

public class Gun : MonoBehaviour
{
    public event EventHandler OnShootWeapon;

    public Transform projectileStartPoint;
    public Projectile projectilePrefab;
    public float fireRateInMilliSeconds = 100f;
    public float projectileVelocity = 35f;

    float nextFireTime = 0f;

    private PhotonView PV;

    private void Awake()
    {
        PV = GetComponent<PhotonView>();
    }

    public void Fire (float damage) {
        if (Time.time > nextFireTime) {
            nextFireTime = Time.time + fireRateInMilliSeconds/1000;
            Shoot(damage);

            OnShootWeapon?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Shoot(float damage) {

        Projectile newProjectile = PhotonNetwork.Instantiate(Path.Combine("PhotonPrefabs", projectilePrefab.name), projectileStartPoint.position, projectileStartPoint.rotation).GetComponent<Projectile>();
        newProjectile.SetProjectileSpeed(projectileVelocity);
        newProjectile.SetProjectileDamage(damage);
    }

}
