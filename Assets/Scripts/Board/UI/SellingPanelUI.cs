using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class SellingPanelUI : MonoBehaviour
{
    [SerializeField] private GameObject ownedPanelUI;
    [SerializeField] private GameObject nameSlotPrefab;
    [SerializeField] private Image colorBar;
    [SerializeField] private Transform contentParent; // ScrollView Content
    [SerializeField] private GameObject DetailPanelUI;
    [SerializeField] private TileInfoUI tileInfoUI; 

    private List<GameObject> slotInstances = new();

    private void Start()
    {
        TilePurchaseManager.OnTilePurchased += OnTilePurchased;
    }

    private void OnDestroy()
    {
        TilePurchaseManager.OnTilePurchased -= OnTilePurchased;
    }

    public void ToggleOwnedTilePanel()
    {
        if (ownedPanelUI == null) return;

        bool isActive = ownedPanelUI.activeSelf;
        ownedPanelUI.SetActive(!isActive);
        if (isActive)
        {
            tileInfoUI.Hide();                      
            DetailPanelUI.SetActive(false);      
            ClearSelectedTile();                
        }
    }

    private void ClearSelectedTile()
    {
        tileInfoUI.SelectedTile = null;
    }

    private void OnEnable()
    {
        RefreshList();
        DetailPanelUI.SetActive(false);
    }

    public void RefreshList()
    {
        // Clear old UI entries
        foreach (var obj in slotInstances)
        {
            Destroy(obj);
        }
        slotInstances.Clear();

        // Get the local player's ID
        int localId = PhotonNetwork.LocalPlayer.ActorNumber;
        List<TileVisualizer> owned = TilePurchaseManager.Instance.GetTilesOwnedBy(localId);

        // Create text UI element for each owned tile
        foreach (var tile in owned)
        {
            GameObject go = Instantiate(nameSlotPrefab, contentParent);

            Image image = go.GetComponent<Image>();
            if (image != null)
            {
                image.color = tile.data.TileColor;
            }

            TMP_Text text = go.GetComponentInChildren<TMP_Text>();
            if (text != null)
            {
                text.text = tile.data.TileName;
            }

            //get tile details after pressing button
            Button btn = go.GetComponent<Button>();
            if (btn != null)
            {
                TileVisualizer capturedTile = tile;
                btn.onClick.AddListener(() =>
                {
                    DetailPanelUI.SetActive(true);
                    tileInfoUI.ShowTileUI(capturedTile);
                });
            }

            slotInstances.Add(go);
        }
    }


    private void OnTilePurchased(TileVisualizer tile)
    {
        if (ownedPanelUI != null && ownedPanelUI.activeSelf)
        {
            RefreshList();
        }
    }

    public void OnClickSellButton()
    {
        TileVisualizer tile = tileInfoUI.SelectedTile;
        if (tile == null) return;

        PlayerMoneyManager.AddMoney(PhotonNetwork.LocalPlayer, tile.data.SellingPrice);

        TilePurchaseManager.Instance.ReleaseSingleTile(tile);

        RefreshList();
        tileInfoUI.Hide();
        DetailPanelUI.SetActive(false);
        ClearSelectedTile();
    }
}
