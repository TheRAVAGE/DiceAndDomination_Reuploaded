using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretController : MonoBehaviour
{
    [Header("Turret Properties:")]
    public TurretProjectile turretProjectilePrefab;
    [SerializeField] private float projectileVelocity = 35f;
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private float turretDamage = 2.5f;
    [SerializeField] private float fireRateInMilliSeconds = 100f;
    [SerializeField] private Material material01;
    [SerializeField] private Material material02;

    [Header("Spawn Points:")]
    public Transform spawnXNeg;
    public Transform spawnYNeg;
    public Transform spawnXPos;
    public Transform spawnYPos;

    float nextFireTime = 0f;

    private void Start() {
        
    }

    private void Update() {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
        if (Time.time > nextFireTime) {
            nextFireTime = Time.time + fireRateInMilliSeconds / 1000f;

            Shoot(spawnXNeg, turretDamage, material01);
            Shoot(spawnYNeg, turretDamage, material02);
            Shoot(spawnXPos, turretDamage, material01);
            Shoot(spawnYPos, turretDamage, material02);

        }
    }

    public void Shoot(Transform point, float damage, Material mat) {
        TurretProjectile newProjectile = Instantiate(turretProjectilePrefab, point.position, point.rotation) as TurretProjectile;
        newProjectile.SetProjectileSpeed(projectileVelocity);
        newProjectile.SetProjectileDamage(damage);
        newProjectile.GetComponent<Renderer>().material = mat;
    }

}
