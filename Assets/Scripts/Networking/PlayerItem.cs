using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine.UI;
using ExitGames.Client.Photon;
using System.Collections.Generic;

public class PlayerItem : MonoBehaviourPunCallbacks
{
    // KEYS
    private const string CLAN_ICON = "ClanIcon";
    private const string READY = "Ready";

    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private Image readyIndicatorImage;
    [SerializeField] private Button readyButton;
    [SerializeField] private GameObject readyCanvas;
    [SerializeField] private GameObject leftArrowButton;
    [SerializeField] private GameObject rightArrowButton;
    [SerializeField] private Image clanImage;
    [SerializeField] private Sprite[] clanSprites;

    [Header("Transfer Models")]
    [SerializeField] private MeshFilter body;
    [SerializeField] private MeshFilter hat;
    [SerializeField] private MeshRenderer bodyRenderer;
    [SerializeField] private Transform hatTransform;

    [SerializeField] private CustomiserSO types => CharacterCustomiser.Instance.GetTypes();

    private TextMeshProUGUI readyButtonText;
    private bool isReady = false;

    private Hashtable playerProperties = new Hashtable();
    private Player player;

    private bool hideButton;

    private void Awake()
    {
        readyButtonText = readyButton.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        readyButton.onClick.AddListener(ToggleReadyStatus);
    }

    public void SetUp(Player _player)
    {
        playerNameText.text = _player.NickName;
        player = _player;

        if (!_player.CustomProperties.ContainsKey(CLAN_ICON) && PhotonNetwork.IsMasterClient)
        {
            int newIcon = GetNextAvailableClanIcon();
            Hashtable props = new Hashtable { { CLAN_ICON, newIcon } };
            _player.SetCustomProperties(props);
        }

        UpdatePlayerItem(player);

        bool hideReadyCanvas = _player.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber;
        readyCanvas.SetActive(hideReadyCanvas);

        if (_player.CustomProperties.ContainsKey(READY))
        {
            isReady = (bool)_player.CustomProperties[READY];
            UpdateReadyUI();
        }

        // Hide Arrow Buttons 
        hideButton = _player.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber;
        rightArrowButton.SetActive(hideButton);
        leftArrowButton.SetActive(hideButton);
    }

    public void ToggleReadyStatus()
    {
        isReady = !isReady;

        Hashtable props = new Hashtable { { READY, isReady } };
        PhotonNetwork.LocalPlayer.SetCustomProperties(props);

        UpdateReadyUI();
    }

    private void UpdateReadyUI()
    {
        readyIndicatorImage.color = isReady ? Color.green : Color.red;
        readyButtonText.text = isReady ? "Ready" : "Not Ready";

        // Disable arrow buttons when ready
        leftArrowButton.GetComponent<Button>().interactable = !isReady;
        rightArrowButton.GetComponent<Button>().interactable = !isReady;
    }

    public void OnClickLeftArrow()
    {
        int currentIcon = (int)playerProperties[CLAN_ICON];
        int newIcon = GetNextAvailableClanIcon(currentIcon, false);

        playerProperties[CLAN_ICON] = newIcon;
        PhotonNetwork.SetPlayerCustomProperties(playerProperties);
    }

    public void OnClickRightArrow()
    {
        int currentIcon = (int)playerProperties[CLAN_ICON];
        int newIcon = GetNextAvailableClanIcon(currentIcon, true);

        playerProperties[CLAN_ICON] = newIcon;
        PhotonNetwork.SetPlayerCustomProperties(playerProperties);
    }

    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        if(player == targetPlayer)
        {
            UpdatePlayerItem(targetPlayer);
        }

        if (changedProps.ContainsKey(READY))
        {
            isReady = (bool)changedProps[READY];
            UpdateReadyUI();
        }
    }

    public override void OnJoinedRoom()
    {
        // Reset Ready status when player joins room

        LobbyManager.Instance.CheckIfGameCanStart();

        Hashtable props = new Hashtable { { READY, false } };
        PhotonNetwork.LocalPlayer.SetCustomProperties(props);
        UpdateReadyUI();
    }

    public override void OnLeftRoom()
    {
        // Reset Ready status when player leaves room

        LobbyManager.Instance.CheckIfGameCanStart();

        Hashtable props = new Hashtable { { READY, false } };
        PhotonNetwork.LocalPlayer.SetCustomProperties(props);
        UpdateReadyUI();
    }

    private void UpdatePlayerItem(Player player)
    {
        // Store the Clan Sticker in photon properties
        if (player.CustomProperties.ContainsKey(CLAN_ICON))
        {
            clanImage.sprite = clanSprites[(int)player.CustomProperties[CLAN_ICON]];
            playerProperties[CLAN_ICON] = (int)player.CustomProperties[CLAN_ICON];
        }
        else
        {
            playerProperties[CLAN_ICON] = 0;
        }

        if(player.CustomProperties.ContainsKey("Body") && 
            player.CustomProperties.ContainsKey("Colour") && 
            player.CustomProperties.ContainsKey("Hat"))
        {
            string body = (string)player.CustomProperties["Body"];
            string colour = (string)player.CustomProperties["Colour"];
            string hat = (string)player.CustomProperties["Hat"];

            SetPlayerAppearance(body, colour, hat);
        }
    }

    private List<int> GetUsedClanIcons()
    {
        List<int> usedIcons = new List<int>();
        foreach (Player p in PhotonNetwork.PlayerList)
        {
            if (p.CustomProperties.ContainsKey(CLAN_ICON))
            {
                usedIcons.Add((int)p.CustomProperties[CLAN_ICON]);
            }
        }
        return usedIcons;
    }

    private int GetNextAvailableClanIcon(int currentIcon, bool increment)
    {
        List<int> usedIcons = GetUsedClanIcons();
        int newIcon = currentIcon;

        do
        {
            newIcon = increment ? (newIcon + 1) % clanSprites.Length : (newIcon - 1 + clanSprites.Length) % clanSprites.Length;
        } 
        while (usedIcons.Contains(newIcon));

        return newIcon;
    }

    private int GetNextAvailableClanIcon()
    {
        List<int> usedIcons = new List<int>();

        foreach(Player p in PhotonNetwork.PlayerList)
        {
            if (p.CustomProperties.ContainsKey(CLAN_ICON))
            {
                usedIcons.Add((int)p.CustomProperties[(CLAN_ICON)]);
            }
        }

        for(int i = 0; i < clanSprites.Length; i++)
        {
            if (!usedIcons.Contains(i))
            {
                return i;
            }
        }

        return 0;
    }

    public void SetPlayerAppearance(string bodyType, string colourType, string hatType)
    {
        for(int i = 0;i < types.bodyTypesSO.Length;i++) 
        {
            if (types.bodyTypesSO[i].typeName == bodyType)
            {
                body.sharedMesh = types.bodyTypesSO[i].mesh;
                hatTransform.localPosition = types.bodyTypesSO[i].hatHeight;
                break;
            }
        }
        for (int i = 0; i < types.coloursSO.Length; i++)
        {
            if (types.coloursSO[i].typeName == colourType)
            {
                bodyRenderer.material.color = types.coloursSO[i].colour;
                break;
            }
        }
        for (int i = 0; i < types.hatTypesSO.Length; i++)
        {
            if (types.hatTypesSO[i].typeName == hatType)
            {
                hat.sharedMesh = types.hatTypesSO[i].mesh;
                break;
            }
        }

    }
}
