using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class TurretProjectile : MonoBehaviour
{
    float projectileSpeed = 10f;
    float currentProjectileDamage = 0f;

    public PhotonView PV;

    private void Start() {
        PV = GetComponent<PhotonView>();
        Destroy(gameObject, 10f);
    }

    public void SetProjectileSpeed(float newSpeed) {
        projectileSpeed = newSpeed;
    }
    public void SetProjectileDamage(float damage) {

        currentProjectileDamage = damage;
    }

    void Update() {
        transform.Translate(Vector3.forward * Time.deltaTime * projectileSpeed);

    }
    void OnTriggerEnter(Collider other) {

        if (other.gameObject.tag == "Wall" || other.gameObject.tag == "Bullet" || other.gameObject.tag == "ArenaPlayer") {
            Destroy(this.gameObject);
        }
    }
    void OnCollisionEnter(Collision collision) {
        Destroy(this.gameObject);
    }

    public float GetProjectileDamage() {
        return currentProjectileDamage;
    }
}
