using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;

public class TileInfoUI : MonoBehaviour
{
    [Header("UI Text References")]
    public TMP_Text tileNameText;
    public TMP_Text descriptionText;
    public TMP_Text ownerText;

    public TMP_Text priceText;
    public TMP_Text sellingPriceText;

    public TMP_Text rentText1;
    public TMP_Text rentText2;
    public TMP_Text rentWithSetText;
    public TMP_Text setNumberText;

    public TMP_Text powerUpText1;
    public TMP_Text powerUpText2;
    public TMP_Text powerUpText3;
    public TMP_Text effectText;

    public TMP_Text DurationText;
    public TMP_Text DurationWithSetText;

    [Header("Color Display")]
    public TMP_Text colorGroupText;
    public Image nameColorBar;
    public Image powerColorBar;

    //TileVisualizer currentSelectedTile;
    public TileVisualizer SelectedTile { get; set; }

    public void ShowTileUI(TileVisualizer tile)
    {
        if (tile == null || tile.data == null)
        {
            Debug.LogWarning("[TileInfoUI] No tile data to display.");
            return;
        }

        var data = tile.data;
        SelectedTile = tile;

        if (tileNameText != null)
            tileNameText.text = tile.data.TileName;

        if (descriptionText != null)
            descriptionText.text = tile.data.Description;

        priceText.text = $"${data.BuyingPrice}";
        rentText1.text = $"${data.Rent}";
        rentText2.text = $"${data.Rent}";
        rentWithSetText.text = $"${data.RentWithSet}";
        sellingPriceText.text = $"${data.SellingPrice}";
        setNumberText.text = data.NumRequiredForSet.ToString();

        powerUpText1.text = data.PowerupString.ToString();
        powerUpText2.text = data.PowerupString.ToString();
        powerUpText3.text = data.PowerupString.ToString();
        effectText.text = data.EffectOfPowerup;

        DurationText.text = data.Duration.ToString();
        DurationWithSetText.text =data.DurationWithSet.ToString();

        colorGroupText.text = data.ColorGroup.ToString();
        if (nameColorBar != null)
            nameColorBar.color = data.TileColor;
        if (powerColorBar != null)
            powerColorBar.color = data.TileColor;

        ///-----Set Owner-----
        if (ownerText != null)
        {
            if (tile.isOwned)
            {
                int ownerId = tile.ownerPlayerId;
                Player ownerPlayer = PhotonNetwork.CurrentRoom?.GetPlayer(ownerId);

                ownerText.text = ownerPlayer != null ? ownerPlayer.NickName : "Unknown";
            }
            else
            {
                ownerText.text = "";
            }

            gameObject.SetActive(true);//show UI
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}