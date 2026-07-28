using Game.Board;
using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurnManager : MonoBehaviourPunCallbacks
{
    public static TurnManager Instance { get; private set; }

    private List<Player> eliminatedPlayers = new();
    public bool IsPaused { get; set; } = false;

    [Header("Object References")]
    [SerializeField] private DiceManager dice;

    [Header("UI References")]
    [SerializeField] private Button rollingDiceButton;
    [SerializeField] public Button endTurnButton;
    [SerializeField] private TextMeshProUGUI playerNicknameText;
    [SerializeField] private TextMeshProUGUI roundText;
    [SerializeField] private PlayerListUI playerListUI;

    private Player[] players;
    private int currentTurnIndex = 0;
    private string nickname;
    private int roundCounter = 0;
    private const int maxRounds = 20;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        endTurnButton.onClick.AddListener(() =>
        {
            EndTurn();
            endTurnButton.interactable = false;
        });

        dice.OnDiceLanded += Dice_OnDiceLanded;

        SetPlayerNickname();
        playerListUI.SetPlayers(PhotonNetwork.PlayerList);
        UpdateTurnUI();
        UpdateUIState();
    }

    //-----UI state management------
    private void Dice_OnDiceLanded(object sender, System.EventArgs e)
    {
        if (IsPaused) return;
        if (!IsLocalPlayerEliminated())
            SetEndButtonState(true);
        rollingDiceButton.interactable = false;
    }

    public void SetEndButtonState(bool isInteractable)
    {
        if (IsMyTurn() && !IsLocalPlayerEliminated())
        {
            endTurnButton.interactable = isInteractable;
        }
        else
        {
            endTurnButton.interactable = false;
        }
    }

    public void UpdateUIState()
    {
        bool isMyTurn = IsMyTurn();
        bool isActive = isMyTurn && !IsLocalPlayerEliminated();

        rollingDiceButton.interactable = isActive;
        endTurnButton.interactable = false;
    }

    public Button GetRollingDiceButton()
    {
        return rollingDiceButton;
    }
    //-----Turn Management------
    public void EndTurn()
    {
        if (IsPaused)
        {
            Debug.Log("[TurnManager] ¡ú Aborted EndTurn(): game is paused");
            return;
        }
        if (!IsMyTurn() && !PhotonNetwork.IsMasterClient) return;

        int nextIndex = currentTurnIndex;
        int playersChecked = 0;

        // Call an RPC to update turn index on all clients
        while (playersChecked < PhotonNetwork.PlayerList.Length)
        {
            nextIndex = (nextIndex + 1) % PhotonNetwork.PlayerList.Length;
            playersChecked++;
            if (!eliminatedPlayers.Contains(PhotonNetwork.PlayerList[nextIndex]))
                break;
        }
        photonView.RPC(nameof(RPC_SetTurn), RpcTarget.All, nextIndex);
    }

    [PunRPC]
    private void RPC_SetTurn(int newTurnIndex)
    {
        if (IsPaused) return;

        if (newTurnIndex == 0)
        {
            roundCounter++;

            if (roundCounter >= maxRounds)
            {
                HandleGameOver();
                return;
            }
        }
        currentTurnIndex = newTurnIndex;
        TransferTurnTo(currentTurnIndex);
        UpdateUIState();
    }

    private void TransferTurnTo(int index)
    {
        if (IsPaused) return;
        if (PhotonNetwork.PlayerList.Length == 0) return;

        Player targetPlayer = PhotonNetwork.PlayerList[index];

        // Transfer dice ownership to the next player
        dice.GetPhotonView().TransferOwnership(targetPlayer.ActorNumber);
        // Reset the dice for the new player's turn
        dice.ResetDice();

        UpdateTurnUI();
        UpdateUIState();

        if (targetPlayer == PhotonNetwork.LocalPlayer)
        {
            rollingDiceButton.interactable = true;
        }
    }

    public int GetCurrentTurn()
    {
        return currentTurnIndex;
    }

    // -----UI update------
    private void UpdateTurnUI()
    {
        if (PhotonNetwork.PlayerList.Length == 0) return;

        SetPlayerNickname();

        playerListUI.HighlightTurn(currentTurnIndex);

        if (roundText != null)
            roundText.text = $"Round {roundCounter+1}/{maxRounds}";
    }

    private void SetPlayerNickname()
    {
        string currentNickname = PhotonNetwork.PlayerList[currentTurnIndex].NickName;
        playerNicknameText.text = currentNickname + "'s" + " Turn";
    }

    // -----Room Event------
    /// <summary>
    /// Resets turn index when a player leaves the room.
    /// </summary>
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        Debug.Log($"[TurnManager] Detected player LEFT: {otherPlayer?.NickName} IsLocal: {otherPlayer?.IsLocal}");
        playerListUI.SetPlayers(PhotonNetwork.PlayerList);
        UpdateTurnUI();

        TilePurchaseManager.Instance.ReleaseTilesOwnedBy(otherPlayer);//release tile
        if (PhotonNetwork.IsMasterClient)
        {
            if (PhotonNetwork.PlayerList.Length > 0)
            {
                currentTurnIndex %= PhotonNetwork.PlayerList.Length;
                dice.GetPhotonView().TransferOwnership(PhotonNetwork.PlayerList[currentTurnIndex].ActorNumber);
            }
        }

        UpdateUIState();
    }

    /// <summary>
    ///Refresh UI to include new player
    /// </summary>
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log($"[TurnManager] Player {newPlayer.NickName} entered the room.");
        
        playerListUI.SetPlayers(PhotonNetwork.PlayerList);
        UpdateTurnUI();
    }

    //-----Eliminate Player Event-------
    public void EliminateFromTurn(Player player)
    {
        if (!eliminatedPlayers.Contains(player))
        {
            eliminatedPlayers.Add(player);
            Debug.Log($"[TurnManager] Removed {player.NickName} from turn order.");

            if (PhotonNetwork.IsMasterClient && PhotonNetwork.PlayerList[currentTurnIndex] == player)
            {
                EndTurn(); 
            }
        }
    }

    public bool IsLocalPlayerEliminated()
    {
        return eliminatedPlayers.Contains(PhotonNetwork.LocalPlayer);
    }

    public bool IsMyTurn()
    {
        return PhotonNetwork.LocalPlayer == PhotonNetwork.PlayerList[currentTurnIndex];
    }

    //-----Game Ends Event-------
    /// <summary>
    /// Handle event after Game Ends
    /// </summary>
    private void HandleGameOver()
    {
        Debug.Log("GAME OVER! Reached maximum rounds.");
        //count score
        FindObjectOfType<ScoreManager>().CalculateFinalScores();
    }
}
