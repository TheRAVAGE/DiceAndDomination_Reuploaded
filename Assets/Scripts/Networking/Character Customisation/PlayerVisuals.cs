using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class PlayerVisuals : MonoBehaviourPunCallbacks
{
    [Header("Board Player")]
    [SerializeField] private MeshFilter boardBody;
    [SerializeField] private MeshFilter boardHat;
    [SerializeField] private MeshRenderer boardBodyRenderer;
    [SerializeField] private Transform boardHatTransform;

    [Header("Arena Player")]
    [SerializeField] private MeshFilter arenaBody;
    [SerializeField] private MeshFilter arenaHat;
    [SerializeField] private MeshRenderer arenaBodyRenderer;
    [SerializeField] private Transform arenaHatTransform;

    [Header("All Types")]
    [SerializeField] private CustomiserSO types;

    private void Start()
    {
        ApplyAppearance();
    }

    private void ApplyAppearance()
    {
        Player owner = photonView.Owner;

        if (owner.CustomProperties.ContainsKey("Body") &&
            owner.CustomProperties.ContainsKey("Colour") &&
            owner.CustomProperties.ContainsKey("Hat"))
        {
            string body = (string)owner.CustomProperties["Body"];
            string colour = (string)owner.CustomProperties["Colour"];
            string hat = (string)owner.CustomProperties["Hat"];

            SetAppearanceForBoardPlayer(body, colour, hat);
            SetAppearanceForArenaPlayer(body, colour, hat);
        }
    }

    #region Set Appearance For Players
    public void SetAppearanceForBoardPlayer(string bodyType, string colourType, string hatType)
    {
        for (int i = 0; i < types.bodyTypesSO.Length; i++)
        {
            if (types.bodyTypesSO[i].typeName == bodyType)
            {
                boardBody.sharedMesh = types.bodyTypesSO[i].mesh;
                boardHatTransform.localPosition = types.bodyTypesSO[i].hatHeight;
                break;
            }
        }

        for (int i = 0; i < types.coloursSO.Length; i++)
        {
            if (types.coloursSO[i].typeName == colourType)
            {
                boardBodyRenderer.material.color = types.coloursSO[i].colour;
                break;
            }
        }

        for (int i = 0; i < types.hatTypesSO.Length; i++)
        {
            if (types.hatTypesSO[i].typeName == hatType)
            {
                boardHat.sharedMesh = types.hatTypesSO[i].mesh;
                break;
            }
        }
    }

    public void SetAppearanceForArenaPlayer(string bodyType, string colourType, string hatType)
    {
        for (int i = 0; i < types.bodyTypesSO.Length; i++)
        {
            if (types.bodyTypesSO[i].typeName == bodyType)
            {
                arenaBody.sharedMesh = types.bodyTypesSO[i].mesh;
                arenaHatTransform.localPosition = types.bodyTypesSO[i].hatHeight;
                break;
            }
        }

        for (int i = 0; i < types.coloursSO.Length; i++)
        {
            if (types.coloursSO[i].typeName == colourType)
            {
                arenaBodyRenderer.material.color = types.coloursSO[i].colour;
                break;
            }
        }

        for (int i = 0; i < types.hatTypesSO.Length; i++)
        {
            if (types.hatTypesSO[i].typeName == hatType)
            {
                arenaHat.sharedMesh = types.hatTypesSO[i].mesh;
                break;
            }
        }
    }
    #endregion

    public override void OnPlayerPropertiesUpdate(Player targetPlayer, ExitGames.Client.Photon.Hashtable changedProps)
    {
        if (targetPlayer == photonView.Owner)
        {
            ApplyAppearance();
        }
    }
}
