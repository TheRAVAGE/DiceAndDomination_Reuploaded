using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using System.Linq;

public class LobbyManager : MonoBehaviourPunCallbacks
{
    public static LobbyManager Instance { get; private set; }

    // KEYS
    private const string READY = "Ready";

    [Header("Join Room")]
    [SerializeField] private TMP_InputField roomCodeInputField;
    [SerializeField] private GameObject lobbyMenu;
    [SerializeField] private GameObject roomMenu;
    [SerializeField] private GameObject mainVirtualCamera;
    [SerializeField] private TextMeshProUGUI roomName;

    [Header("Buttons")]
    [SerializeField] private Button leaveRoomButton;
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;

    [Header("Room Items")]
    [SerializeField] private RoomItem roomItemPrefab;
    [SerializeField] private Transform contentObject;

    [Header("Player Items")]
    [SerializeField] private PlayerItem playerItemPrefab;
    [SerializeField] private Transform[] playerItemParent;
    [SerializeField] private float timeBetweenUpdates = 1.25f;

    [SerializeField] private TextMeshProUGUI usernameText;

    private float nextUpdateTime;
    private List<RoomItem> roomItemsList = new List<RoomItem>();
    private List<PlayerItem> playerItemsList = new List<PlayerItem>();
    private List<RoomInfo> cachedRoomList = new List<RoomInfo>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        PhotonNetwork.JoinLobby();

        leaveRoomButton.onClick.AddListener(OnLeaveRoom);
        startButton.onClick.AddListener(OnStartGame);

        usernameText.text = GameManager.Instance.GetPlayerName();
        quitButton.onClick.AddListener(OnQuitGame);
    }

    public override void OnJoinedRoom()
    {
        lobbyMenu.SetActive(false);
        roomMenu.SetActive(true);
        mainVirtualCamera.SetActive(false);
        roomName.text = "Room Name: " + PhotonNetwork.CurrentRoom.Name;
        UpdatePlayerList();
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        cachedRoomList = roomList;

        if(Time.time >= nextUpdateTime)
        {
            UpdateRoomList(cachedRoomList);
            nextUpdateTime = Time.time + timeBetweenUpdates;
        }
    }

    private void UpdateRoomList(List<RoomInfo> roomList)
    {
        foreach(RoomItem item in roomItemsList)
        {
            Destroy(item.gameObject);
        }
        roomItemsList.Clear();

        foreach(RoomInfo room in roomList)
        {
            RoomItem newRoom = Instantiate(roomItemPrefab, contentObject);
            newRoom.SetUpRoomName(room.Name);
            newRoom.SetUpPlayerCount(room.PlayerCount, room.MaxPlayers);

            // Check if the room is full
            if(room.PlayerCount >= room.MaxPlayers)
            {
                newRoom.gameObject.SetActive(false);
            }
            else
            {
                newRoom.gameObject.SetActive(true);
            }

            roomItemsList.Add(newRoom);
        }
    }

    // Button Click --> Called in the JoinRoomMenu Script
    public void OnRefreshRoomList()
    {
        UpdateRoomList(cachedRoomList);
    }

    public void OnLeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    public override void OnLeftRoom()
    {
        if (roomMenu == null || lobbyMenu == null) return;

        roomMenu.SetActive(false);
        lobbyMenu.SetActive(true);
        mainVirtualCamera.SetActive(true);

        UpdatePlayerList();
    }

    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.CurrentRoom.IsVisible = true;
            PhotonNetwork.CurrentRoom.IsOpen = true;
        }

        CheckIfGameCanStart();
    }

    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();
    }

    private void UpdatePlayerList()
    {
        foreach(PlayerItem item in playerItemsList)
        {
            Destroy(item.gameObject);
        }
        playerItemsList.Clear();

        if (PhotonNetwork.CurrentRoom == null) return;

        List<Transform> availableSpawnpoints = playerItemParent.ToList();
        int spawnpointIndex = 0;

        foreach(KeyValuePair<int, Player> player in PhotonNetwork.CurrentRoom.Players)
        {
            if(spawnpointIndex >= availableSpawnpoints.Count)
            {
                return;
            }

            PlayerItem newPlayerItem = Instantiate(playerItemPrefab, availableSpawnpoints[spawnpointIndex].position, availableSpawnpoints[spawnpointIndex].rotation);
            newPlayerItem.transform.parent = availableSpawnpoints[spawnpointIndex].transform;
            newPlayerItem.SetUp(player.Value);
            playerItemsList.Add(newPlayerItem);

            spawnpointIndex++;
        } 
    }

    #region Ready Up System
    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        if (changedProps.ContainsKey(READY))
        {
            UpdatePlayerList();
            CheckIfGameCanStart();
        }
    }

    public void CheckIfGameCanStart()
    {
        // Hide for non master
        if (!PhotonNetwork.IsMasterClient)
        {
            startButton.gameObject.SetActive(false);
            return;
        }

        if(PhotonNetwork.CurrentRoom.PlayerCount >= 2 && AreAllPlayersReady())
        {
            startButton.gameObject.SetActive(true);
        }
        else
        {
            startButton.gameObject.SetActive(false);
        }
    }

    private bool AreAllPlayersReady()
    {
        foreach (KeyValuePair<int, Player> player in PhotonNetwork.CurrentRoom.Players)
        {
            if(!player.Value.CustomProperties.ContainsKey(READY) || !(bool)player.Value.CustomProperties[READY])
            {
                return false; // if any player is not ready, return false
            }
        }
        return true; // All players are ready
    }
    #endregion

    #region Update Player List
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdatePlayerList();
        CheckIfGameCanStart();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdatePlayerList();
        CheckIfGameCanStart();
    }
    #endregion

    public void OnStartGame()
    {
        // No more players will be able to join when the game has started
        PhotonNetwork.CurrentRoom.IsVisible = false;
        PhotonNetwork.CurrentRoom.IsOpen = false;

        // Resets the READY status for all players
        foreach(Player player in PhotonNetwork.PlayerList)
        {
            Hashtable props = new Hashtable { { READY, false } };
            player.SetCustomProperties(props);
        }

        PhotonNetwork.LoadLevel("Game");
    }

    private void OnQuitGame()
    {
        Application.Quit();
    }
}
