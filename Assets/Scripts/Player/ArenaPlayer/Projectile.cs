using Photon.Pun;
using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    float projectileSpeed = 10f;
    float currentProjectileDamage = 0f;

    private PhotonView PV;

    private void Awake()
    {
        PV = GetComponent<PhotonView>();
    }

    private void Start()
    {
        StartCoroutine(DestroyAfterDelay(5f));
    }

    public void SetProjectileSpeed(float newSpeed) 
    {
        projectileSpeed = newSpeed;
    }
    public void SetProjectileDamage(float damage) {

        currentProjectileDamage = damage;
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * projectileSpeed);

    }
    private void OnTriggerEnter(Collider other) {

        DestroyProjectile();
    }
    private void OnCollisionEnter(Collision collision) {
        DestroyProjectile();
    }

    public float GetProjectileDamage() {
        return currentProjectileDamage;
    }
    private void DestroyProjectile()
    {
        PV.RPC(nameof(RPC_ProjectileDestroySelf), PV.Owner);
    }

    [PunRPC]
    public void RPC_ProjectileDestroySelf() {
        if (PV != null && PV.IsMine) {
            PhotonNetwork.Destroy(this.gameObject);
        }
    }

    private IEnumerator DestroyAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        DestroyProjectile();
    }
}
