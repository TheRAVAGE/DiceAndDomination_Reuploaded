using UnityEngine;
using Photon.Pun;

public class MortarProjectile : MonoBehaviour {
    
    private Rigidbody rb;
    public GameObject impactFX;

    public float knockbackRadius = 3f;
    public float knockbackForce = 10f;
    public LayerMask playerLayer;

    private PhotonView PV;

    void Awake() {
        PV = GetComponent<PhotonView>();
        rb = GetComponent<Rigidbody>();
    }

    [PunRPC]
    public void RPC_Launch(Vector3 velocity) {
        rb.velocity = velocity;
    }

    private void OnCollisionEnter(Collision collision) {

        if (PV.IsMine)
        {
            Knockback();
            PV.RPC(nameof(RPC_SpawnImpactFX), RpcTarget.All, transform.position);
            PhotonNetwork.Destroy(gameObject);
        }
    }
    public void Knockback()
    {
        Vector3 explosionPos = transform.position;
        Collider[] colliders = Physics.OverlapSphere(explosionPos, knockbackRadius, playerLayer);
        Debug.Log("Found colliders: " + colliders.Length);
        foreach (Collider hit in colliders)
        {
            PhotonView targetPV = hit.GetComponent<PhotonView>();
            if (targetPV != null && !targetPV.IsMine)
            {
                Vector3 forceDir = (hit.transform.position - explosionPos).normalized;

                // Remove y-axis 
                forceDir.y = 0f;
                forceDir.Normalize();

                targetPV.RPC("RPC_ApplyKnockback", targetPV.Owner, forceDir * knockbackForce);
            }
        }
    }

    [PunRPC]
    private void RPC_SpawnImpactFX(Vector3 position)
    {
        if(impactFX != null)
        {
            GameObject fx = Instantiate(impactFX, position, Quaternion.identity);
            Destroy(fx, 1f);
        }
    }

    public float GetSlowAmount() {
        return 100f;
    }
    public float GetSlowDuration() {
        return 5f;
    }

}