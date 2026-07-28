using UnityEngine;
using Photon.Realtime;
using TMPro;
using UnityEngine.UI;

public class RoomItem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI roomName;
    [SerializeField] private TextMeshProUGUI playerCount;
    [SerializeField] private Button roomItemButton;

    private JoinRoomMenu joinRoomMenu;

    private void Awake()
    {
        joinRoomMenu = FindObjectOfType<JoinRoomMenu>();
    }

    private void Start()
    {
        roomItemButton.onClick.AddListener(OnRoomItemSelect);
    }

    public void SetUpRoomName(string _roomName)
    {
        roomName.text = _roomName;
    }

    public void SetUpPlayerCount(int _playerCount, int maxPlayers)
    {
        playerCount.text = _playerCount.ToString() + "/" + maxPlayers.ToString();
    }

    public void OnRoomItemSelect()
    {
        joinRoomMenu.JoinRoom(roomName.text);
    }
}
