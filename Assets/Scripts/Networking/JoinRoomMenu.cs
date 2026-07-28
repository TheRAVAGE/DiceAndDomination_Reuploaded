using UnityEngine;
using Photon.Pun;
using TMPro;
using UnityEngine.UI;

public class JoinRoomMenu : MonoBehaviourPunCallbacks
{
    [Header("Join Room")]
    [SerializeField] private TMP_InputField roomCodeInputField;
    [SerializeField] private Button joinViaCodeButton;
    [SerializeField] private Button joinRandomRoomButton;
    [SerializeField] private Button refreshRoomListButton;

    private TextMeshProUGUI joinViaCodeButtonText;

    private void Awake()
    {
        joinViaCodeButtonText = joinViaCodeButton.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        joinViaCodeButton.onClick.AddListener(JoinByCode);
        joinRandomRoomButton.onClick.AddListener(JoinRandomRoom);
        refreshRoomListButton.onClick.AddListener(LobbyManager.Instance.OnRefreshRoomList);
    }

    public void JoinRoom(string roomName)
    {
        PhotonNetwork.JoinRoom(roomName);
    }

    private void JoinByCode()
    {
        if (roomCodeInputField.text.Length >= 1)
        {
            PhotonNetwork.JoinRoom(roomCodeInputField.text);
            joinViaCodeButtonText.text = "Joining...";
        }
    }

    private void JoinRandomRoom()
    {
        PhotonNetwork.JoinRandomRoom();
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        joinViaCodeButtonText.text = "Room Not Found";
        Debug.Log(message);
    }
}
