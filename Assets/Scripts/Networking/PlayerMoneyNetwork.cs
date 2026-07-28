using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles synchronized money transfers using Photon RPCs
/// </summary>
public class PlayerMoneyNetwork : MonoBehaviourPunCallbacks
{
    public static PlayerMoneyNetwork Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    // Called locally to request a global payment
    public void RequestPayPlayer(int payerId, int receiverId, int amount)
    {
        photonView.RPC(nameof(RPC_PayPlayer), RpcTarget.All, payerId, receiverId, amount);
    }

    [PunRPC]
    private void RPC_PayPlayer(int payerId, int receiverId, int amount)
    {
        Player payer = PhotonNetwork.CurrentRoom.GetPlayer(payerId);
        Player receiver = PhotonNetwork.CurrentRoom.GetPlayer(receiverId);

        if (payer == null || receiver == null || payer == receiver) return;

        int payerMoney = PlayerMoneyManager.GetMoney(payer);
        if (payerMoney <= 0) return;
        int actualAmount = Mathf.Min(payerMoney, amount);

        PlayerMoneyManager.SubtractMoney(payer, actualAmount);
        PlayerMoneyManager.AddMoney(receiver, actualAmount);

        Debug.Log($" {payer.NickName} paid ${actualAmount} to {receiver.NickName}");
    }
}
