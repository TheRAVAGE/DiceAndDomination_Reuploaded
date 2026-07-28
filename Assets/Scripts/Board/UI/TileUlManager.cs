using Photon.Pun;
using Photon.Pun.Demo.PunBasics;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages the display and interaction of tile UI panels
/// when a player lands on a tile
/// </summary>
public class TileUlManager : MonoBehaviour
{
    [SerializeField] private TileInfoUI tileUI;
    public GameObject TileCanvas;
    public GameObject panelOwned;
    public GameObject panelNotOwned;
    public GameObject paneOwnedSelf;
    public GameObject rewardPanel;
    public TMPro.TMP_Text rewardText;
    [SerializeField] private Button buyButton;

    private TileVisualizer currentTargetTile;

    void OnEnable()
    {
        BoardPlayer.OnPlayerLandedTile += HandleTileLanded;
        TilePurchaseManager.OnTilePurchased += OnTilePurchased;
        BoardPlayer.OnPassedStartTile += StartPointReward;
    }

    void OnDisable()
    {
        BoardPlayer.OnPlayerLandedTile -= HandleTileLanded;
        TilePurchaseManager.OnTilePurchased -= OnTilePurchased;
        BoardPlayer.OnPassedStartTile -= StartPointReward;
    }

    // refresh UI
    void OnTilePurchased(TileVisualizer tile)
    {
        HandleTileLanded(tile); 
    }

    void HandleTileLanded(TileVisualizer tile)
    {

        if (!TurnManager.Instance.IsMyTurn())
        {
            Debug.Log("[UI] Not your turn ¡ª skip tile UI");
            return;
        }

        if (tileUI == null || tile == null) return;
        if (TurnManager.Instance.IsLocalPlayerEliminated()) return;

        currentTargetTile = tile;
        tileUI.ShowTileUI(tile);

        int localId = PhotonNetwork.LocalPlayer.ActorNumber;
        bool isOwned = tile.isOwned;
        bool isMine = isOwned && tile.ownerPlayerId == localId;
        bool isOther = isOwned && tile.ownerPlayerId != localId;
        bool isAvailable = !isOwned;

        panelOwned.SetActive(isOther);
        panelNotOwned.SetActive(isAvailable);
        paneOwnedSelf.SetActive(isMine);

        if (buyButton != null)
        {
            int playerMoney = PlayerMoneyManager.GetMoney(PhotonNetwork.LocalPlayer);
            bool canAfford = playerMoney >= tile.data.BuyingPrice;
            buyButton.interactable = isAvailable && canAfford;
            buyButton.gameObject.SetActive(isAvailable);
        }

        bool canEndTurn = true;

        if (isOther)
        {
            canEndTurn = false;
        }

        TurnManager.Instance.SetEndButtonState(canEndTurn);
    }

    void StartPointReward(Player player)
    {
        if (player == Photon.Pun.PhotonNetwork.LocalPlayer)
        {
            rewardText.text = $"+$1000 for passing START!";
            rewardPanel.SetActive(true);

            // auto-hide after 3 seconds
            Invoke(nameof(HidePanel), 3f);
        }
    }

    void HidePanel()
    {
        rewardPanel.SetActive(false);
    }

    public void OnPayButtonClicked()
    {
        if (currentTargetTile == null || !currentTargetTile.isOwned) return;

        Player owner = PhotonNetwork.CurrentRoom.GetPlayer(currentTargetTile.ownerPlayerId);
        if (owner == null || owner == PhotonNetwork.LocalPlayer) return;

        int price = currentTargetTile.data.Rent;

        PlayerMoneyNetwork.Instance.RequestPayPlayer(
             PhotonNetwork.LocalPlayer.ActorNumber,          // payerId
             owner.ActorNumber,                                             // receiverId
             price
        );

        TileCanvas.SetActive(false);
        TurnManager.Instance.SetEndButtonState(true);
    }

    public void OnBuyButtonClicked()
    {
        if (currentTargetTile == null) return;

        TilePurchaseManager.Instance.TryPurchaseTile(currentTargetTile);

        // Hide UI after successful purchase
        TileCanvas.SetActive(false);
    }

    public void OnBattleButtonClicked()
    {
        int tileNumber = currentTargetTile.tileNumber;
        int ownerId = currentTargetTile.ownerPlayerId;
        int challengerId = PhotonNetwork.LocalPlayer.ActorNumber;

        TileCanvas.SetActive(false);
        //mainCanvas.SetActive(false);

        PhotonView pv = ModeSwitchManager.Instance.photonView;
        pv.RPC("RPC_RequestStartBattle", RpcTarget.MasterClient, ownerId, challengerId, tileNumber);
    }

}
