using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CreateRoomMenu : MonoBehaviourPunCallbacks
{
    [Header("Buttons")]
    [SerializeField] private Button createRoomButton;
    [SerializeField] private TMP_InputField roomInputField;

    [Header("Private/Public Toggle")]
    [SerializeField] private Toggle privateToggle;

    [Header("Change MaxPlayers")]
    [SerializeField] private Button leftArrowButton;
    [SerializeField] private Button rightArrowButton;
    [SerializeField] private TextMeshProUGUI maxPlayersText;

    private int maxPlayers = 4;
    private TextMeshProUGUI createRoomButtonText;

    private void Awake()
    {
        createRoomButtonText = createRoomButton.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        createRoomButton.onClick.AddListener(OnCreateRoom);

        leftArrowButton.onClick.AddListener(DecrementMaxPlayers);
        rightArrowButton.onClick.AddListener(IncrementMaxPlayers);
        UpdateMaxPlayerUI();

        string roomName = PhotonNetwork.CurrentRoom.Name;
        PlayFabTileStatic.ClearOwnershipForRoom(roomName);
    }

    public void OnCreateRoom()
    {
        if (roomInputField.text.Length >= 1)
        {
            // RoomOptions
            RoomOptions roomOptions = new RoomOptions();
            roomOptions.MaxPlayers = maxPlayers;
            roomOptions.IsVisible = !privateToggle.isOn;
            roomOptions.IsOpen = true;
            roomOptions.BroadcastPropsChangeToAll = true;

            PhotonNetwork.CreateRoom(roomInputField.text, roomOptions);
            //createRoomButtonText.text = "Creating...";

            Debug.Log(privateToggle.isOn ? "Creating a private room" : "Creating a public room");
            Debug.Log("Set to " + maxPlayers + " Max Players");
        }
    }

    #region Change MaxPlayers
    private void DecrementMaxPlayers()
    {
        if(maxPlayers > 2)
        {
            maxPlayers--;
        }
        else
        {
            maxPlayers = 4;
        }
        UpdateMaxPlayerUI();
    }

    private void IncrementMaxPlayers()
    {
        if (maxPlayers < 4)
        {
            maxPlayers++;
        }
        else
        {
            maxPlayers = 2;
        }
        UpdateMaxPlayerUI();
    }

    private void UpdateMaxPlayerUI()
    {
        maxPlayersText.text = "Max Players: " + maxPlayers.ToString();
    }

    public int GetMaxPlayers()
    {
        return maxPlayers;
    }
    #endregion

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        StartCoroutine(DisplayRoomFailMessage());
        Debug.Log(message);
    }

    private IEnumerator DisplayRoomFailMessage()
    {
        createRoomButtonText.text = "Failed to create";
        yield return new WaitForSeconds(2f);
        createRoomButtonText.text = "Create";
    }
}
