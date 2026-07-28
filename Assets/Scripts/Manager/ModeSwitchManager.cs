using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;
using TMPro;
using System;

public enum ArenaRole
{
    Owner = 0,
    Challenger = 1,
    Spectator1 = 2,
    Spectator2 = 3
}

/// <summary>
/// SwitchAllPlayersMode(true) ¡ú switch everyone to Arena visuals.
/// SwitchAllPlayersMode(false) ¡ú switch everyone back to Board visuals.
/// StartBattle(ownerId, challengerId) ¡ú internal call to SwitchAllPlayersMode(true),
/// EndBattle() ¡ú restore saved board positions and switch back to Board visuals.
/// </summary>
public class ModeSwitchManager : MonoBehaviourPunCallbacks
{
    public class OnBattleEventArgs : EventArgs
    {
        public string ownerNickname;
        public string challengerNickname;
    }
    public event EventHandler<OnBattleEventArgs> OnStartBattle;
    public event Action<BattleManager> OnBattleManagerCreated;

    public static ModeSwitchManager Instance { get; private set; }
    private static Transform[] arenaSpawnPoints;
    private bool isSwitchingMode = false;
    private bool isEndingBattle = false;
    private TileVisualizer battleTile;

    [SerializeField] private GameObject canvasButtons;
    private Dictionary<int, Vector3> originalBoardPositions = new();

    private BattleManager battleManagerInstance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    /// <summary>
    /// Switch mode for all players.
    /// </summary>
    public void SwitchAllPlayersMode(bool toArena)
    {
        if (isSwitchingMode) return;
        isSwitchingMode = true;

        foreach (Player p in PhotonNetwork.PlayerList)
        {
            var ctrl = PlayerController.GetByActorId(p.ActorNumber);
            if (ctrl != null)
                ctrl.photonView.RPC("SwitchModeRPC", RpcTarget.All, toArena);
        }

        if (!toArena)
            isSwitchingMode = false;
    }

    /// <summary>
    /// Gets a predefined spawn point in the Arena based on the player's role.
    /// </summary>
    public static Transform GetSpawnPointForRole(ArenaRole role)
    {
        if (arenaSpawnPoints == null)
        {
            GameObject holder = GameObject.FindGameObjectWithTag("ArenaSpawns");
            if (holder != null)
            {
                arenaSpawnPoints = new Transform[holder.transform.childCount];
                for (int i = 0; i < holder.transform.childCount; i++)
                {
                    arenaSpawnPoints[i] = holder.transform.GetChild(i);
                }
            }
        }

        int index = (int)role;
        if (arenaSpawnPoints != null && index < arenaSpawnPoints.Length)
        {
            return arenaSpawnPoints[index];
        }
        return null;
    }

    /// <summary>
    /// Save positions, switch visuals, and assign battle roles in Arena.
    /// Assign power up to tile owner
    /// </summary>
    public void StartBattle(int ownerId, int challengerId, TileVisualizer tile)
    {
        OnStartBattle?.Invoke(this, new OnBattleEventArgs
        {
            ownerNickname = GetNicknameByActorId(ownerId),
            challengerNickname = GetNicknameByActorId(challengerId)
        });

        battleTile = tile;
        TurnManager.Instance.IsPaused = true;

        //Hide button UI
        photonView.RPC("SetCanvasButtonActive", RpcTarget.All, false);

        // Save current board positions
        originalBoardPositions.Clear();


        foreach (Player p in PhotonNetwork.PlayerList)
        {
             var ctrl = PlayerController.GetByActorId(p.ActorNumber);
             if (ctrl != null && ctrl.boardPlayer != null)
             {
                 originalBoardPositions[p.ActorNumber] = ctrl.boardPlayer.transform.position;
                 Debug.Log($"[ModeSwitchManager] Saved position for player {p.NickName}: {ctrl.boardPlayer.transform.position}");
                }
             }
        if (originalBoardPositions.Count > 0)
        {
            // Switch all player to Arena
            SwitchAllPlayersMode(true);
        }

        // Assign Owner and Challenger
        PlayerController.GetByActorId(ownerId)?
            .photonView.RPC("SetArenaPosition", RpcTarget.All, (int)ArenaRole.Owner);
        PlayerController.GetByActorId(challengerId)?
            .photonView.RPC("SetArenaPosition", RpcTarget.All, (int)ArenaRole.Challenger);

        //Assign Inspectors based on remaining players
        List<Player> others = new List<Player>(PhotonNetwork.PlayerList);
        var room = PhotonNetwork.CurrentRoom;
        others.Remove(room.GetPlayer(ownerId));
        others.Remove(room.GetPlayer(challengerId));

        // Dynamic inspector count
        if (others.Count >= 1)
        {
            PlayerController.GetByActorId(others[0].ActorNumber)?
                .photonView.RPC("SetArenaPosition", RpcTarget.All, (int)ArenaRole.Spectator1);
        }
        if (others.Count >= 2)
        {
            PlayerController.GetByActorId(others[1].ActorNumber)?
                .photonView.RPC("SetArenaPosition", RpcTarget.All, (int)ArenaRole.Spectator2);
        }

        //Assign power up to owner
        PowerUpType pType = tile.data.Powerup;
        float durSecs = tile.data.Duration;
        var ownerCtrl = PlayerController.GetByActorId(ownerId);
        if (ownerCtrl != null)
        {
            ownerCtrl.GetComponentInChildren<ArenaPlayerRPC>()?
                .photonView.RPC(nameof(ArenaPlayerRPC.RPC_ApplyPowerUp),
                        RpcTarget.All,
                        (int)pType,
                        durSecs);             // enum ¡ú int
        }


        //Instantiate Battle Manager
        if (PhotonNetwork.IsMasterClient)
        {
            var bmObj = PhotonNetwork.Instantiate(
                "PhotonPrefabs/BattleManager", Vector3.zero, Quaternion.identity);
            bmObj.GetComponent<BattleManager>()
                 .Init(ownerId, challengerId, battleTile);

            battleManagerInstance = bmObj.GetComponent<BattleManager>();

            OnBattleManagerCreated?.Invoke(battleManagerInstance);
        }
    }

    /// <summary>
    /// Restore saved board positions and switch back to Board visuals.
    /// </summary>
    public void EndBattle()
    {
        if (isEndingBattle) return;
        isEndingBattle = true;

        TurnManager.Instance.IsPaused = false;

        photonView.RPC("SetCanvasButtonActive", RpcTarget.All, true);

        //Send board player back to board
        if (originalBoardPositions.Count == 0)
        {
            foreach (Player p in PhotonNetwork.PlayerList)
            {
                var ctrl = PlayerController.GetByActorId(p.ActorNumber);
                if (ctrl != null)
                {
                    ctrl.photonView.RPC("SwitchModeRPC", RpcTarget.All, false);
                }
            }
        }
        else
        {
            foreach (var kvp in originalBoardPositions)
            {
                var ctrl = PlayerController.GetByActorId(kvp.Key);
                if (ctrl != null && ctrl.boardPlayer != null)
                {
                    ctrl.boardPlayer.transform.position = kvp.Value;
                    ctrl.photonView.RPC("SwitchModeRPC", RpcTarget.All, false);
                }
            }
        }

        // Force back to baord mode
        int localPlayerId = PhotonNetwork.LocalPlayer.ActorNumber;
        var localCtrl = PlayerController.GetByActorId(localPlayerId);
        if (localCtrl != null)
        {
            Debug.Log("[ModeSwitchManager] Force switching local player to board mode");
            localCtrl.SwitchMode(false);
        }
        photonView.RPC("UpdateUIAfterBattle", RpcTarget.All);

        originalBoardPositions.Clear();
        isSwitchingMode = false;

        StartCoroutine(DelayDestroy());

        isEndingBattle = false;
    }

    private IEnumerator DelayDestroy()
    {
        yield return new WaitForSeconds(1f);

        //destory battle manager
        BattleManager[] battleManagers = FindObjectsOfType<BattleManager>();
        foreach (var bm in battleManagers)
        {
            if (PhotonNetwork.IsMasterClient && bm.photonView != null)
            {
                PhotonNetwork.Destroy(bm.gameObject);
            }
        }
    }


    [PunRPC]
    public void RPC_RequestStartBattle(int ownerId, int challengerId, int tileNumber)
    {
        if (!PhotonNetwork.IsMasterClient) return;

        TileVisualizer tile = FindTileByNumber(tileNumber);
        if (tile != null)
        {
            StartBattle(ownerId, challengerId, tile);
        }
    }

    private TileVisualizer FindTileByNumber(int tileNumber)
    {
        foreach (var tile in FindObjectsOfType<TileVisualizer>())
        {
            if (tile.tileNumber == tileNumber)
                return tile;
        }
        return null;
    }


    // End battle
    [PunRPC]
    public void RPC_RequestEndBattle()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            EndBattle();
        }
    }

    [PunRPC]
    private void UpdateUIAfterBattle()
    {
        // Save the current state of the rolling dice button
        bool rollingDiceButtonState = false;
        Button rollingDiceButton = TurnManager.Instance.GetRollingDiceButton();
        if (rollingDiceButton != null)
        {
            rollingDiceButtonState = rollingDiceButton.interactable;
        }

        // Update all UI states
        TurnManager.Instance.UpdateUIState();

        // Restore the saved state of the rolling dice button
        if (rollingDiceButton != null)
        {
            rollingDiceButton.interactable = rollingDiceButtonState;
        }

        // Check if the local player is the current turn player
        bool isMyTurn = TurnManager.Instance.IsMyTurn();
        bool isEliminated = TurnManager.Instance.IsLocalPlayerEliminated();

        // Set the End Turn button
        if (isMyTurn && !isEliminated)
        {
            TurnManager.Instance.SetEndButtonState(true);
        }
    }

    [PunRPC]
    private void SetCanvasButtonActive(bool active)
    {
        canvasButtons.SetActive(active);
    }

    public BattleManager GetBattleManagerInstance()
    {
        return battleManagerInstance;
    }

    private string GetNicknameByActorId(int actorId)
    {
        if (PhotonNetwork.CurrentRoom.Players.TryGetValue(actorId, out Player player))
        {
            return player.NickName;
        }
        return "Unknown";
    }
}
