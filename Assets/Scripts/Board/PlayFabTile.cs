using UnityEngine;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;

public class PlayFabTile : MonoBehaviourPunCallbacks
{
    public static PlayFabTile Instance { get; private set; }
    private bool areTilesInitialized = false;
    private float checkTimer = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(CleanupOnStart());
    }

    private void Update()
    {
        // Check if tiles need initialization
        if (areTilesInitialized) return;

        checkTimer -= Time.deltaTime;
        if (checkTimer <= 0)
        {
            checkTimer = 0.5f;
            CheckTileInitialization();
        }
    }

    private IEnumerator CleanupOnStart()
    {
        // Wait a moment to ensure Photon connection is ready
        yield return new WaitForSeconds(2.0f);

        if (PhotonNetwork.IsMasterClient)
        {
            CleanupRoomData();
        }
    }

    private void CheckTileInitialization()
    {
        // Check if all required components are ready
        if (TileCSVReader.Instance.tilesdata == null) return;

        TileVisualizer[] tiles = FindObjectsOfType<TileVisualizer>();
        areTilesInitialized = true;
        if (PhotonNetwork.InRoom) LoadTileOwnership();
    }

    public override void OnJoinedRoom()
    {
        base.OnJoinedRoom();
        if (areTilesInitialized) LoadTileOwnership();
    }

    // Load tile ownership data from PlayFab
    private void LoadTileOwnership()
    {
        string roomKey = GetRoomKey();
        PlayFabClientAPI.GetUserData(
            new GetUserDataRequest { Keys = new List<string> { roomKey } },
            OnTileDataReceived,
            error => Debug.LogWarning("[PlayFab] Load error: " + error.ErrorMessage)
        );
    }

    // Process tile data received from PlayFab
    private void OnTileDataReceived(GetUserDataResult result)
    {
        string roomKey = GetRoomKey();
        if (result.Data == null || !result.Data.ContainsKey(roomKey)) return;

        string tileData = result.Data[roomKey].Value;
        if (string.IsNullOrEmpty(tileData)) return;

        Dictionary<int, int> tileOwnership = ParseTileData(tileData);
        ApplyTileOwnership(tileOwnership);
    }

    // Parse tile data from string format into dictionary
    private Dictionary<int, int> ParseTileData(string tileData)
    {
        Dictionary<int, int> ownership = new Dictionary<int, int>();
        string[] entries = tileData.Split('|');

        foreach (string entry in entries)
        {
            if (string.IsNullOrEmpty(entry)) continue;

            string[] parts = entry.Split(':');
            if (parts.Length == 2 &&
                int.TryParse(parts[0], out int tileNumber) &&
                int.TryParse(parts[1], out int ownerId))
            {
                ownership[tileNumber] = ownerId;
            }
        }

        return ownership;
    }

    // Apply ownership data to tile objects
    private void ApplyTileOwnership(Dictionary<int, int> tileOwnership)
    {
        if (TilePurchaseManager.Instance == null) return;

        foreach (var tile in FindObjectsOfType<TileVisualizer>())
        {
            if (tileOwnership.TryGetValue(tile.tileNumber, out int ownerId) &&
                !tile.isOwned && ownerId != -1)
            {
                Debug.Log($"[PlayFab] Setting tile {tile.tileNumber} owner to {ownerId}");
                TilePurchaseManager.Instance.AssignTileToPlayer(tile, ownerId);
            }
        }
    }

    public void SaveTileOwnership()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        List<string> tileEntries = new List<string>();
        foreach (var tile in FindObjectsOfType<TileVisualizer>())
        {
            tileEntries.Add($"{tile.tileNumber}:{tile.ownerPlayerId}");
        }

        string tileData = string.Join("|", tileEntries);
        PlayFabClientAPI.UpdateUserData(
            new UpdateUserDataRequest
            {
                Data = new Dictionary<string, string> { { GetRoomKey(), tileData } }
            },
            result => Debug.Log("[PlayFab] Tile ownership data saved successfully"),
            error => Debug.LogWarning("[PlayFab] Save error: " + error.ErrorMessage)
        );
    }

    //-----Room event-----
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        base.OnPlayerLeftRoom(otherPlayer);
        if (PhotonNetwork.IsMasterClient)
        {
            TilePurchaseManager.Instance.ReleaseTilesOwnedBy(otherPlayer);
            // Save the updated ownership data with a slight delay
            Invoke("SaveTileOwnership", 0.5f);
        }
    }

    public override void OnLeftRoom()
    {
        base.OnLeftRoom();
        CleanupRoomData();
    }

    private void OnApplicationQuit()
    {
        CleanupRoomData();
    }

    // Clear room data to prevent accumulation between games
    private void CleanupRoomData()
    {
        if (!PhotonNetwork.InRoom) return;

        string roomKey = GetRoomKey();
        PlayFabClientAPI.UpdateUserData(
            new UpdateUserDataRequest
            {
                Data = new Dictionary<string, string> { { roomKey, "" } }
            },
            null, null
        );
    }

    private string GetRoomKey()
    {
        return "TileOwnership_Room_" + PhotonNetwork.CurrentRoom.Name;
    }

}