using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using System;
using System.Linq;
using Photon.Realtime;

/// <summary>
/// Manages purchase Tile and set ownership
/// </summary>
public class TilePurchaseManager : MonoBehaviourPunCallbacks
{
    public static TilePurchaseManager Instance { get; private set; }

    public static event Action<TileVisualizer> OnTilePurchased;

    private List<TileVisualizer> ownedTiles = new();
    //public IReadOnlyList<TileVisualizer> OwnedTiles => ownedTiles;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void TryPurchaseTile(TileVisualizer tile)
    {
        if (tile == null || tile.isOwned) return;

        int price = tile.data.BuyingPrice;
        int currentMoney = PlayerMoneyManager.GetMoney(PhotonNetwork.LocalPlayer);

        if (currentMoney > price)
        {
            PlayerMoneyManager.SetMoney(PhotonNetwork.LocalPlayer, currentMoney - price);

            AssignTileToPlayer(tile, PhotonNetwork.LocalPlayer.ActorNumber);

            //update tile count
            // newCount = GetOwnedTileCount(PhotonNetwork.LocalPlayer.ActorNumber);
            //UpdateTileCount(PhotonNetwork.LocalPlayer.ActorNumber, newCount);
        }
    }

    public void AssignTileToPlayer(TileVisualizer tile, int playerId)
    {
        if (tile == null) return;

        tile.photonView.RPC("RPC_AssignOwner", RpcTarget.AllBuffered, playerId);

        if (!ownedTiles.Contains(tile))
            ownedTiles.Add(tile);

        UpdateTileCount(playerId, GetOwnedTileCount(playerId));
        OnTilePurchased?.Invoke(tile);

        //playgab method
        if (PlayFabTile.Instance != null)
            PlayFabTile.Instance.SaveTileOwnership();
    }

    public void UpdateTileOwnershipCache(TileVisualizer tile)
    {
        ownedTiles.RemoveAll(t => t.tileNumber == tile.tileNumber);

        if (tile.ownerPlayerId == PhotonNetwork.LocalPlayer.ActorNumber)
        {
            ownedTiles.Add(tile);
        }
    }

    public static void UpdateTileCount(int playerId, int count)
    {
        Player player = PhotonNetwork.CurrentRoom?.GetPlayer(playerId);
        if (player != null)
        {

            ExitGames.Client.Photon.Hashtable props = new() { { "TileCount", count } };
            player.SetCustomProperties(props);
        }
    }


    // -----Count property----
    //Find all of the tiles player owned based on ID
    public List<TileVisualizer> GetTilesOwnedBy(int playerId)
    {
        return ownedTiles.FindAll(t => t.ownerPlayerId == playerId);
    }

    //Count the number of tiles player has based on ID
    public int GetOwnedTileCount(int playerId)
    {
        return ownedTiles.Count(t => t.ownerPlayerId == playerId);
    }


    // -----Remove tile ownership----
    public void ReleaseTilesOwnedBy(Player player)


    {
        int playerId = player.ActorNumber;
        foreach (var tile in ownedTiles.ToList())
        {
            if (tile.ownerPlayerId == playerId)
            {
                ReleaseSingleTile(tile);
            }
        }

        Debug.Log($"[TileManager] Released all tiles owned by {player.NickName}");
        UpdateTileCount(playerId, 0);

        //playgab method
        if (PlayFabTile.Instance != null)
            PlayFabTile.Instance.SaveTileOwnership();
    }

    public void ReleaseSingleTile(TileVisualizer tile)
    {
        if (tile == null) return;

        if (ownedTiles.Contains(tile))
        {
            ownedTiles.Remove(tile);
        }

        tile.photonView.RPC("RPC_AssignOwner", RpcTarget.AllBuffered, -1); 

        UpdateTileCount(tile.ownerPlayerId, GetOwnedTileCount(tile.ownerPlayerId));
        tile.ForceUpdate();

        //playgab method
        if (PlayFabTile.Instance != null)
            PlayFabTile.Instance.SaveTileOwnership();
    }

    public void ClearOwnedTiles()
    {
        ownedTiles.Clear();
        UpdateTileCount(PhotonNetwork.LocalPlayer.ActorNumber, 0);
    }
}
