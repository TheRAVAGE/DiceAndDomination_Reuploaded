using Photon.Pun;
using UnityEngine;

public class BoardSounds : MonoBehaviour
{
    private PhotonView PV;
    private BoardPlayer boardPlayer;

    private void Awake()
    {
        PV = GetComponent<PhotonView>();
        boardPlayer = GetComponent<BoardPlayer>();
    }

    private void OnEnable()
    {
        // SUBSCRIBE TO EVENTS
        boardPlayer.OnBoardMove += BoardPlayer_OnBoardMove;

        TilePurchaseManager.OnTilePurchased += TilePurchaseManager_OnTilePurchased;
        PlayerMoneyManager.OnUpdateMoney += PlayerMoneyManager_OnUpdateMoney;
    }

    private void OnDisable()
    {
        // UNSUBSCRIBE FROM EVENTS
        boardPlayer.OnBoardMove -= BoardPlayer_OnBoardMove;

        TilePurchaseManager.OnTilePurchased -= TilePurchaseManager_OnTilePurchased;
        PlayerMoneyManager.OnUpdateMoney -= PlayerMoneyManager_OnUpdateMoney;
    }

    #region Events
    private void TilePurchaseManager_OnTilePurchased(TileVisualizer obj)
    {
        PV.RPC(nameof(RPC_PlayTilePurchaseSound), RpcTarget.All);
    }

    private void BoardPlayer_OnBoardMove(object sender, System.EventArgs e)
    {
        PV.RPC(nameof(RPC_PlayMoveSound), RpcTarget.All);
    }
    private void PlayerMoneyManager_OnUpdateMoney(object sender, PlayerMoneyManager.OnAddMoneyEventArgs e)
    {
        //PV.RPC(nameof(RPC_PlayCashSound), RpcTarget.All);
    }
    #endregion

    #region RPCs
    [PunRPC]
    private void RPC_PlayMoveSound()
    {
        AudioManager.Instance.PlayMoveSound();
    }

    [PunRPC]
    private void RPC_PlayTilePurchaseSound()
    {
        AudioManager.Instance.PlayTilePurchaseSound();
    }

    [PunRPC]
    private void RPC_PlayCashSound()
    {
        AudioManager.Instance.PlayCashSound();
    }
    #endregion
}
