using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static PlayerListUI;

public class ScoreManager : MonoBehaviourPunCallbacks
{
    public class PlayerScoreData
    {
        public Player player;
        public int tileCount;
        public int money;

        public PlayerScoreData(Player player, int tileCount, int money)
        {
            this.player = player;
            this.tileCount = tileCount;
            this.money = money;
        }
    }

    [System.Serializable]
    public class RankSlot
    {
        public GameObject scoreSlot;
        public TextMeshProUGUI nicknameText;
        public TextMeshProUGUI moneyText;
        public TextMeshProUGUI tileText;
        public TextMeshProUGUI rankingText;
        public Image clanIconImage;
    }

    [SerializeField] private RankSlot[] rankSlots;
    [SerializeField] private GameObject scoreMenu;
    [SerializeField] private Button lobbyButton;
    [SerializeField] private Button quitButton;
    public Sprite[] clanSprites;

    private void Start()
    {
        // onClick.AddListener runs when a player clicks the button
        lobbyButton.onClick.AddListener(() =>
        {
            StartCoroutine(LeaveRoomAndLoadScene("ConnectToServer"));
        });

        quitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }

    // Calculate and display final scores
    public void CalculateFinalScores()
    {
        Player[] allPlayers = PhotonNetwork.PlayerList;
        List<PlayerScoreData> playerScores = new();

        foreach (var player in allPlayers)
        {
            int tileCount = 0;
            if (player.CustomProperties.TryGetValue("TileCount", out object tileVal))
            {
                tileCount = (int)tileVal;
            }
            int money = PlayerMoneyManager.GetMoney(player);

            playerScores.Add(new PlayerScoreData(player, tileCount, money));
        }

        var sorted = playerScores
            .OrderByDescending(p => p.tileCount)
            .ThenByDescending(p => p.money)
            .ToList();

        DisplayFinalRanking(sorted);
        /*
        Debug.Log("====== Final Ranking ======");
        for (int i = 0; i < sorted.Count; i++)
        {
            Debug.Log($"{i + 1}. {sorted[i].player.NickName} - Tiles: {sorted[i].tileCount}, Money: ${sorted[i].money}");
        }
        */
    }

    private void DisplayFinalRanking(List<PlayerScoreData> sortedPlayers)
    {
        // Activate the score menu
        if (scoreMenu != null)
        {
            scoreMenu.SetActive(true);
        }

        // Set up each player's ranking slot
        for (int i = 0; i < rankSlots.Length; i++)
        {
            if (i < sortedPlayers.Count)
            {
                rankSlots[i].scoreSlot.SetActive(true);

                rankSlots[i].nicknameText.text = sortedPlayers[i].player.NickName;

                rankSlots[i].moneyText.text = $"${sortedPlayers[i].money}";

                rankSlots[i].tileText.text = $"{sortedPlayers[i].tileCount}";

                SetPlayerIcon(rankSlots[i].clanIconImage, sortedPlayers[i].player);

                // Set ranking text (1st, 2nd, 3rd, 4th)
                string rankText = GetRankingSuffix(i + 1);
                rankSlots[i].rankingText.text = rankText;
            }
            else
            {
                // Hide extra ranking slots
                rankSlots[i].scoreSlot.SetActive(false);
            }
        }
    }

    // Get the ranking suffix (1st, 2nd, 3rd, 4th)
    private string GetRankingSuffix(int rank)
    {
        switch (rank)
        {
            case 1:
                return "1st";
            case 2:
                return "2nd";
            case 3:
                return "3rd";
            default:
                return rank + "th";
        }
    }

    // Set player clan icon
    private void SetPlayerIcon(Image iconImage, Player player)
    {
        bool hasIcon = player.CustomProperties.TryGetValue("ClanIcon", out var iconObj);
        int iconIndex = hasIcon ? (int)iconObj : -1;
        bool validIcon = iconIndex >= 0 && iconIndex < clanSprites.Length;

        iconImage.enabled = validIcon;
        if (validIcon)
        {
            iconImage.sprite = clanSprites[iconIndex];
        }
    }


    //----Quit and lobby button----
    // Disconnect the player and load the chosen scene
    private IEnumerator LeaveRoomAndLoadScene(string sceneName)
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
            while (PhotonNetwork.InRoom)
            {
                yield return null;
            }
        }

        PhotonNetwork.Disconnect();
        while (PhotonNetwork.IsConnected)
        {
            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }

    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("ConnectToServer");
    }

}
