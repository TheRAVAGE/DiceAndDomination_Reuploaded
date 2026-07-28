using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using System;

public class BattleManager : MonoBehaviourPunCallbacks
{
    public class OnBattleWinnerEventArgs : EventArgs
    {
        public string winnerNickname;
    }
    public event EventHandler<OnBattleWinnerEventArgs> OnBattleWinner;

    private int ownerId;
    private int challengerId;
    private const float battleDuration = 60f;
    private bool battleEnded = false;
    private TileVisualizer theTile;

    private void Start()
    {
        ArenaPlayerRPC.OnPlayerDied += HandleDeath;
    }

    public void Init(int owner, int challenger, TileVisualizer tileRef)
    {
        ownerId = owner;
        challengerId = challenger;
        theTile = tileRef;

        if (PhotonNetwork.IsMasterClient)
        {
            StartCoroutine(BattleTimer());
        }
    }

    private IEnumerator BattleTimer()
    {
        yield return new WaitForSeconds(battleDuration);
        if (!battleEnded) ResolveByHp();
    }

    private void HandleDeath(int deadActorId)
    {
        Debug.Log($"[BattleManager] Detected death of {deadActorId}");
        if (battleEnded) return;
        battleEnded = true;

        int winnerId = deadActorId == ownerId ? challengerId : ownerId;
        int loserId = deadActorId;

        DoSettle(winnerId, loserId);
    }

    private void ResolveByHp()
    {
        ArenaPlayerRPC owner = FindByActor(ownerId);
        ArenaPlayerRPC chall = FindByActor(challengerId);

        int winnerId = owner.CurrentHp >= chall.CurrentHp ? ownerId : challengerId;
        int loserId = winnerId == ownerId ? challengerId : ownerId;

         DoSettle(winnerId, loserId);
    }

    private void DoSettle(int winnerId, int loserId)
    {
        Debug.Log($"[Battle] Winner={winnerId}  Loser={loserId}");

        OnBattleWinner?.Invoke(this, new OnBattleWinnerEventArgs
        {
            winnerNickname = GetNicknameByActorId(winnerId),
        });

        if (PhotonNetwork.IsMasterClient)
        {
            if (winnerId == ownerId)   // Challenger lost → pay rent
            {
                int rent = theTile.data.Rent;
                PlayerMoneyNetwork.Instance.RequestPayPlayer(
                     payerId: challengerId,
                     receiverId: ownerId,
                     amount: rent);
            }
            else                       // Challenger won → take the tile
            {
                TilePurchaseManager.Instance.AssignTileToPlayer(theTile, challengerId);
            }
        }

        // Return to board mode and resume the turn flow
        if (PhotonNetwork.IsMasterClient)
        {
            ModeSwitchManager.Instance.EndBattle();
        }
        else
        {
            PhotonView modePv = ModeSwitchManager.Instance.photonView;
            modePv.RPC("RPC_RequestEndBattle", RpcTarget.MasterClient);
        }

        // Clean‑up
        //ArenaPlayerRPC.OnPlayerDied -= HandleDeath;
        //PhotonNetwork.Destroy(gameObject); // destroy this BattleManager instance
    }

    private void OnDestroy()
    {
        ArenaPlayerRPC.OnPlayerDied -= HandleDeath;
    }

    private ArenaPlayerRPC FindByActor(int actorId)
    {
        foreach (ArenaPlayerRPC ap in FindObjectsOfType<ArenaPlayerRPC>())
            if (ap.ActorId == actorId) return ap;
        return null;
    }

    private string GetNicknameByActorId(int actorId)
    {
        if(PhotonNetwork.CurrentRoom.Players.TryGetValue(actorId, out Player player))
        {
            return player.NickName;
        }
        return "Unknown";
    }
}
