using System.Collections;
using System.Collections.Generic;
using Photon.Realtime;
using UnityEngine;

public class EnemyPlayerScript : MonoBehaviour
{
    [SerializeField] private float playerMaxHealth = 100f;
    [SerializeField] private float playerBaseDamage = 5f;
    //[SerializeField] private float moveSpeed = 10f;
    //[SerializeField] private float dashSpeed = 30f;
    //[SerializeField] private float dashTimeResetValue = 0.1f;
    //[SerializeField] private float dashCooldownResetValue = 2f;
    //Gives access to the editor for testing  while being private

    private float playerCurrentHealth = 0f;
    private float playerCurrentDamage = 0f;
    private float bulletDamageRecieved;

    private Vector2 inputVector;

    private Rigidbody rigidBody;
    private GunController gunController;

    public HealthBar healthBar;


    void Awake() {
        rigidBody = GetComponent<Rigidbody>();
        gunController = GetComponent<GunController>();
    }

    void Start() {
        playerCurrentHealth = playerMaxHealth;
        healthBar.SetMaxHealth(playerMaxHealth);
        playerCurrentDamage = playerBaseDamage;
    }

    //private void FixedUpdate() {
    //    // Movement using rigidbody
    //    Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y);
    //    Vector3 moveAmount = moveDir * Time.fixedDeltaTime * moveSpeed;

    //    rigidBody.MovePosition(rigidBody.position + moveAmount);
    //}

    void OnTriggerEnter(Collider other) {

        if (other.gameObject.tag == "Bullet") {
            Projectile projectile = other.gameObject.GetComponent<Projectile>();
            bulletDamageRecieved = projectile.GetProjectileDamage();
            Debug.Log($"Dummy recieved Bullet Damage: {bulletDamageRecieved}");
            TakeDamage(bulletDamageRecieved);
            Destroy(other.gameObject);
        } else if (other.gameObject.tag == "TurretBullet") {
            TurretProjectile turretProjectile = other.gameObject.GetComponent<TurretProjectile>();
            bulletDamageRecieved = turretProjectile.GetProjectileDamage();
            Debug.Log($"Dummy recieved Bullet Damage: {bulletDamageRecieved}");
            TakeDamage(bulletDamageRecieved);
            Destroy(other.gameObject);
        }
    }

    private void TakeDamage(float damage) {
        playerCurrentHealth -= damage;
        healthBar.SetHealth(playerCurrentHealth);
        Debug.Log($"Dummy Health: {playerCurrentHealth}");
        if (playerCurrentHealth <= 0) {
            Die();
        }
    }

    private void Die() {
        Debug.Log("Dummy Died"); 
        Destroy(gameObject);
        foreach (Transform child in transform) {
            Destroy(child.gameObject);
        }
    }
}
