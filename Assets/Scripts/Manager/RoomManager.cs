using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using Game.Board;
using Photon.Realtime;

public class RoomManager : MonoBehaviourPunCallbacks
{
    /// <summary>
    /// Detect when switch scenes and instantiate PlayerManager
    /// Do broadcast when someone loses
    /// </summary>

    public static RoomManager Instance;

    [SerializeField] private TilesRoute currentRoute;
    [SerializeField] private Transform spawnpoint;

    private void Awake()
    {
        if (Instance)//checks if another RoomManager exists
        {
            Destroy(gameObject);
            return;
        }
        //DontDestroyOnLoad(gameObject);
        Instance = this;
    }

    public override void OnEnable()
    {
        base.OnEnable();
        SceneManager.sceneLoaded += OnSceneLoaded;
        PlayerMoneyManager.OnPlayerLost += HandlePlayerLost;
    }

    public override void OnDisable()
    {
        base.OnDisable();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        PlayerMoneyManager.OnPlayerLost -= HandlePlayerLost;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode LaodSceneMode)
    {
        if(scene.name =="Game")// Check if this is the game scene (replace with the correct index)
        {
            PhotonNetwork.Instantiate(Path.Combine("PhotonPrefabs", "PlayerManager"), Vector3.zero, Quaternion.identity);
        }
    }

    public Vector3 GetSpawnpointPosition()
    {
        return spawnpoint.position;
    }

    public TilesRoute GetCurrentRoute()
    {
        return currentRoute;
    }

    /// <summary>
    /// Manages event when player loses
    /// </summary>
    private void HandlePlayerLost(Player player)
    {
        Debug.Log($"[Broadcast] {player.NickName} has lost the game!");

        TurnManager.Instance.EliminateFromTurn(player);
        TilePurchaseManager.Instance.ReleaseTilesOwnedBy(player);

        // Local player UI cleanup
        if (player == PhotonNetwork.LocalPlayer)
        {
            TurnManager.Instance.UpdateUIState();
        }
        //End local player's turn
        if (PhotonNetwork.IsMasterClient)
        {
            Player currentPlayer = PhotonNetwork.PlayerList[TurnManager.Instance.GetCurrentTurn()];
            if (currentPlayer == player)
            {
                TurnManager.Instance.EndTurn();
            }
        }
    }
}
