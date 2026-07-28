using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using System;

public static class PlayerMoneyManager
{
    public static event EventHandler<OnAddMoneyEventArgs> OnUpdateMoney;
    public class OnAddMoneyEventArgs : EventArgs
    {
        public int PlayerActorNumber;
        public int Amount;
    }

    private const int defaultStartMoney =3000;
    private const int rewardMoney = 1000;
    public static event Action<Player> OnPlayerLost;

    public static void InitLocalPlayerMoney()
    {
        if (PhotonNetwork.LocalPlayer.CustomProperties.ContainsKey("Money")) return;
        SetMoney(PhotonNetwork.LocalPlayer, defaultStartMoney);
    }

    public static void AddMoney(Player player, int amount)
    {
        int current = GetMoney(player);
        SetMoney(player, current + amount);
    }

    public static void RewardMoney(Player player)
    {
        int current = GetMoney(player);
        SetMoney(player, current + rewardMoney);
    }

    public static void SubtractMoney(Player player, int amount)
    {
        int current = GetMoney(player);
        SetMoney(player, Mathf.Max(0, current - amount));
    }

    public static int GetMoney(Player player)
    {
        if (player.CustomProperties.TryGetValue("Money", out object value))
        {
            return (int)value;
        }
        return 0;
    }

    public static void SetMoney(Player player, int amount)
    {
        ExitGames.Client.Photon.Hashtable props = new()
        {
            { "Money", amount }
        };
        player.SetCustomProperties(props);

        if (amount <= 0)
        {
            Debug.Log($" {player.NickName} has lost the game!");
            OnPlayerLost?.Invoke(player);

            // Auto end turn if local 
            if (player == PhotonNetwork.LocalPlayer &&
            TurnManager.Instance.IsMyTurn())
            {
                TurnManager.Instance.EndTurn();
            }
        }

        // Get the difference
        int previousAmount = 0;
        if (player.CustomProperties.ContainsKey("Money"))
        {
            previousAmount = (int)player.CustomProperties["Money"];
        }

        int deltaAmount = amount - previousAmount;

        OnUpdateMoney?.Invoke(null, new OnAddMoneyEventArgs
        {
            PlayerActorNumber = player.ActorNumber,
            Amount = deltaAmount
        });
    }
}
