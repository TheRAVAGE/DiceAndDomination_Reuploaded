using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerListUI : MonoBehaviourPunCallbacks
{
    [System.Serializable]
    public class PlayerSlot
    {
        public GameObject rootObject;
        public TextMeshProUGUI nicknameText;
        public TextMeshProUGUI moneyText;
        public GameObject turnIndicator;
        public Image clanIconImage;
        public GameObject coin;
        public TextMeshProUGUI coinText;
    }

    [SerializeField] private PlayerSlot[] playerSlots;
    public Sprite[] clanSprites;

    private void Start()
    {
        PlayerMoneyManager.OnUpdateMoney += PlayerMoneyManager_OnUpdateMoney;
    }

    private void OnDestroy()
    {
        PlayerMoneyManager.OnUpdateMoney -= PlayerMoneyManager_OnUpdateMoney;
    }

    /// <summary>
    /// Update the player nick name and money with the current player list.
    /// <summary>
    public void SetPlayers(Player[] players)
    {
        for (int i = 0; i < playerSlots.Length; i++)
        {
            if (i >= players.Length)
            {
                playerSlots[i].rootObject.SetActive(false);
                continue;
            }

            var player = players[i];
            playerSlots[i].rootObject.SetActive(true);
            playerSlots[i].nicknameText.text = player.NickName;

            // Get money from properties
            playerSlots[i].moneyText.text = player.CustomProperties.TryGetValue("Money", out var money)
                ? $"${money}"
                : "$0";

            // Display icon
            bool hasIcon = player.CustomProperties.TryGetValue("ClanIcon", out var iconObj);
            int iconIndex = hasIcon ? (int)iconObj : -1;
            bool validIcon = iconIndex >= 0 && iconIndex < clanSprites.Length;

            playerSlots[i].clanIconImage.enabled = validIcon;
            if (validIcon)
                playerSlots[i].clanIconImage.sprite = clanSprites[iconIndex];

            playerSlots[i].turnIndicator.SetActive(false);
        }
    }

    //Highlight the player whose turn it currently is
    public void HighlightTurn(int index)
    {
        for (int i = 0; i < playerSlots.Length; i++)
        {
            playerSlots[i].turnIndicator.SetActive(i == index);
        }
    }

    // update money amount on UI
    public override void OnPlayerPropertiesUpdate(Player targetPlayer, ExitGames.Client.Photon.Hashtable changedProps)
    {
        if (changedProps.ContainsKey("Money"))
        {
            SetPlayers(PhotonNetwork.PlayerList);
            HighlightTurn(TurnManager.Instance.GetCurrentTurn());
        }
    }

    #region UPDATE MONEY ANIMATION
    private void PlayerMoneyManager_OnUpdateMoney(object sender, PlayerMoneyManager.OnAddMoneyEventArgs e)
    {
        photonView.RPC(nameof(RPC_PlayMoneyPopup), RpcTarget.All, e.PlayerActorNumber, e.Amount);
    }

    public void PlayMoneyPopup(int playerActorNumber, int amount)
    {
        for(int i = 0;i < playerSlots.Length;i++)
        {
            if (playerSlots[i].rootObject.activeSelf &&
                PhotonNetwork.PlayerList[i].ActorNumber == playerActorNumber)
            {
                playerSlots[i].coin.SetActive(true);
                playerSlots[i].coinText.text = (amount >= 0 ? "+" : "-") + $"${Mathf.Abs(amount)}";

                StartCoroutine(HideCoinAfterDelay(playerSlots[i].coin, 2f));
                break;
            }
        }
    }

    [PunRPC]
    public void RPC_PlayMoneyPopup(int playerActorNumber, int amount)
    {
        PlayMoneyPopup(playerActorNumber, amount);
    }
    private IEnumerator HideCoinAfterDelay(GameObject coinObject, float delay)
    {
        yield return new WaitForSeconds(delay);
        coinObject.SetActive(false);
    }
    #endregion
}
