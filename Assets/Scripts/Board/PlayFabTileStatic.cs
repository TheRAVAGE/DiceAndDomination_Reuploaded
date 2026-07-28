using PlayFab.ClientModels;
using PlayFab;
using System.Collections.Generic;
using UnityEngine;

public class PlayFabTileStatic
{
    public static void ClearOwnershipForRoom(string roomName)
    {
        string key = "TileOwnership_Room_" + roomName;

        var request = new UpdateUserDataRequest
        {
            Data = new Dictionary<string, string> { { key, "" } }
        };

        PlayFabClientAPI.UpdateUserData(
            request,
            result => Debug.Log("[PlayFab] Tile ownership data cleared for room: " + roomName),
            error => Debug.LogWarning("[PlayFab] Failed to clear tile ownership: " + error.ErrorMessage)
        );
    }
}
