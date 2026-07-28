using UnityEngine;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine.UI;
using TMPro;
using Photon.Pun;

public class PlayfabLeaderboard : MonoBehaviour
{
    public static PlayfabLeaderboard Instance { get; private set; }

    [SerializeField] private GameObject rankingItem;
    [SerializeField] private Transform contentTransform;

    [Header("Buttons")]
    [SerializeField] private Button rankingButton;
    [SerializeField] private Button getAroundPlayerButton;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SendLeaderboardData(Random.Range(10, 100));

        rankingButton.onClick.AddListener(() =>
        {
            GetLeaderboardData();
        });

        getAroundPlayerButton.onClick.AddListener(() =>
        {
            GetLeaderboardAroundPlayer();
        });
    }

    // Send the amount of wins to the playfab leaderboard database
    public void SendLeaderboardData(int score)
    {
        var request = new UpdatePlayerStatisticsRequest
        {
            Statistics = new List<StatisticUpdate>
            {
                new StatisticUpdate
                {
                    StatisticName = "AmountOfWins",
                    Value = score
                }
            }
        };
        PlayFabClientAPI.UpdatePlayerStatistics(request, OnLeaderboardUpdate, OnError);
    }

    private void OnLeaderboardUpdate(UpdatePlayerStatisticsResult result)
    {
        Debug.Log("Successful leaderboard sent");
    }

    // Called on button click --> Get the leaderboard data from playfab
    private void GetLeaderboardData()
    {
        var request = new GetLeaderboardRequest
        {
            StatisticName = "AmountOfWins",
            StartPosition = 0,
            MaxResultsCount = 10,
        };
        PlayFabClientAPI.GetLeaderboard(request, OnGetLeaderboardData, OnError);
    }

    // Update leaderboard info on UI
    private void OnGetLeaderboardData(GetLeaderboardResult result)
    {
        foreach(Transform item in contentTransform)
        {
            Destroy(item.gameObject);
        }

        foreach(var item in result.Leaderboard)
        {
            GameObject itemObject = Instantiate(rankingItem, contentTransform);
            TextMeshProUGUI[] texts = itemObject.GetComponentsInChildren<TextMeshProUGUI>();
            texts[0].text = "#" + (item.Position + 1).ToString();
            texts[1].text = item.DisplayName;
            texts[2].text = item.StatValue.ToString();
        }
    }

    // Called on button click --> Shows the players leaderboard data
    private void GetLeaderboardAroundPlayer()
    {
        var request = new GetLeaderboardAroundPlayerRequest
        {
            StatisticName = "AmountOfWins",
            MaxResultsCount = 10
        };
        PlayFabClientAPI.GetLeaderboardAroundPlayer(request, OnGetLeaderboardAroundPlayer, OnError);
    }

    private void OnGetLeaderboardAroundPlayer(GetLeaderboardAroundPlayerResult result)
    {
        foreach (Transform item in contentTransform)
        {
            Destroy(item.gameObject);
        }

        foreach (var item in result.Leaderboard)
        {
            GameObject itemObject = Instantiate(rankingItem, contentTransform);
            TextMeshProUGUI[] texts = itemObject.GetComponentsInChildren<TextMeshProUGUI>();
            texts[0].text = "#" + (item.Position + 1).ToString();
            texts[1].text = item.DisplayName;
            texts[2].text = item.StatValue.ToString();

            if(item.PlayFabId == GameManager.Instance.GetPlayerID())
            {
                texts[0].color = Color.red;
                texts[1].color = Color.red;
                texts[2].color = Color.red;
            }
        }
    }

    private void OnError(PlayFabError error)
    {
        Debug.Log(error.GenerateErrorReport());
    }
}
