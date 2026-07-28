using UnityEngine;
using Game.Board;
using System.Text.RegularExpressions;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class TileVisualizer : MonoBehaviourPunCallbacks
{
    private PhotonView PV;
    public TilesData data { get; private set; }

    [Header("Tile Data Source")]
    [Range(1, 27)]
    public int tileNumber = 1;

    [Header("References")]
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Image clanIconImage;

    [Header("Owner State")]
    public int ownerPlayerId = -1; // -1 = unowned
    public bool isOwned => ownerPlayerId != -1;

    [Header("Clan Icon Sprites")]
    public Sprite[] clanSprites;

    private void Reset()
    {
        // Auto-detect tile number from GameObject name
        var match = Regex.Match(gameObject.name, @"\d+");
        if (match.Success)
            tileNumber = int.Parse(match.Value);
    }

    private void OnValidate()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            UpdateTileVisual(); // Editor preview
        }
#endif
    }

    private void Awake()
    {
        PV = GetComponent<PhotonView>();
    }

    private void Start()
    {
        // Clone material at runtime to avoid shared changes
        if (targetRenderer != null && 
            !targetRenderer.material.name.Contains("Instance"))
        {
            targetRenderer.material = new Material(targetRenderer.material);
        }
        clanIconImage.enabled = false;
        UpdateTileVisual();
    }

    public void ForceUpdate()
    {
        UpdateTileVisual();
    }

    #region UpdateTile color,name,description
    void UpdateTileVisual()
    {
        if (TileCSVReader.Instance == null || 
            TileCSVReader.Instance.tilesdata == null) return;

        TilesData found = TileCSVReader.Instance.tilesdata.Find
            (t => t.RouteNumber == tileNumber);
        if (found == null)
        {
            Debug.LogWarning($"No tile data for tile number {tileNumber}");
            return;
        }

        data = found; // Cache data for external access

        //Set color
        if (targetRenderer != null)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                targetRenderer.sharedMaterial.color = found.TileColor;
                EditorUtility.SetDirty(targetRenderer.sharedMaterial);
                SceneView.RepaintAll();
            }
            else
#endif
            {
                targetRenderer.material.color = found.TileColor;
            }
        }

        //Set icon
        if (clanIconImage != null)
        {
            if (isOwned && clanSprites != null && clanSprites.Length > 0)
            {
                Player player = GetPlayerById(ownerPlayerId);
                if (player != null && player.CustomProperties.ContainsKey("ClanIcon"))
                {
                    int clanIconIndex = (int)player.CustomProperties["ClanIcon"];
                    if (clanIconIndex >= 0 && clanIconIndex < clanSprites.Length)
                    {
                        clanIconImage.sprite = clanSprites[clanIconIndex];
                        clanIconImage.enabled = true;
                    }
                    else
                    {
                        clanIconImage.enabled = false;
                        clanIconImage.sprite = null;
                    }
                }
                else
                {
                    clanIconImage.enabled = false;
                    clanIconImage.sprite = null;
                }
            }
            else
            {
                clanIconImage.enabled = false;
                clanIconImage.sprite = null;
            }
        }
    }
    #endregion

    //Get photon player
    private Player GetPlayerById(int playerId)
    {
        foreach (var p in PhotonNetwork.PlayerList)
        {
            if (p.ActorNumber == playerId)
                return p;
        }
        return null;
    }

    [PunRPC]
    public void RPC_AssignOwner(int playerId)
    {
        int oldOwnerId = ownerPlayerId;
        ownerPlayerId = playerId;

        if (oldOwnerId == -1 && playerId != -1)  // Purchase case
        {
            Player buyer = GetPlayerById(playerId);
            string buyerName = buyer != null ? buyer.NickName : "Unknown";
            Debug.Log($"[Purchase] Tile{tileNumber}({(data?.TileName ?? "")}) purchased by {buyerName}");
        }
        else if (oldOwnerId != -1 && playerId == -1) // Release case
        {
            Player seller = GetPlayerById(oldOwnerId);
            string sellerName = seller != null ? seller.NickName : "Unknown";
            Debug.Log($"[Release] Tile{tileNumber}({(data?.TileName ?? "")}) released by {sellerName}");
        }
        UpdateTileVisual();

        TilePurchaseManager.Instance?.UpdateTileOwnershipCache(this);
    }
}
