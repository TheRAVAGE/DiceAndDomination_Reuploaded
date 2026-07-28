using Photon.Pun;
using UnityEngine;

public class ArenaEffects : MonoBehaviour
{
    [Header("Particle Effects")]
    [SerializeField] private ParticleSystem hitEffect;
    [SerializeField] private ParticleSystem destroyEffect;

    private ArenaPlayerRPC arena;
    private ArenaHealth arenaHealth;
    private PhotonView PV;

    private void Awake()
    {
        PV = GetComponent<PhotonView>();
        arena = GetComponent<ArenaPlayerRPC>();
        arenaHealth = GetComponent<ArenaHealth>();
    }

    private void Start()
    {
        ArenaPlayerRPC.OnPlayerDied += ArenaPlayerRPC_OnPlayerDied;
        arenaHealth.OnPlayerHit += ArenaHealth_OnPlayerHit;
    }


    private void OnDestroy()
    {
        ArenaPlayerRPC.OnPlayerDied -= ArenaPlayerRPC_OnPlayerDied;
        arenaHealth.OnPlayerHit -= ArenaHealth_OnPlayerHit;
    }

    #region Events
    private void ArenaHealth_OnPlayerHit(object sender, System.EventArgs e)
    {
        PV.RPC(nameof(RPC_PlayHitEffect), RpcTarget.All);
    }

    private void ArenaPlayerRPC_OnPlayerDied(int actorId)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            PV.RPC(nameof(RPC_SpawnDestroyEffect), RpcTarget.All, actorId);
        }
    }
    #endregion

    #region RPCs
    [PunRPC]
    private void RPC_SpawnDestroyEffect(int actorId)
    {
        if (PV.OwnerActorNr != actorId) return;

        GameObject effect = Instantiate(destroyEffect.gameObject,
                arena.transform.position,
                Quaternion.identity
                );

        Destroy(effect, 1f);
    }

    [PunRPC]
    private void RPC_PlayHitEffect()
    {
        hitEffect.Play();
    }
    #endregion

}
