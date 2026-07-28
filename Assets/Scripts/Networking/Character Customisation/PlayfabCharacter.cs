using UnityEngine;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using ExitGames.Client.Photon;
using Photon.Pun;
using UnityEngine.UI;

public class PlayfabCharacter : MonoBehaviour
{
    [SerializeField] private CharacterCustomiser characterCustomiser;

    [Header("Buttons")]
    [SerializeField] private Button saveButton;
    [SerializeField] private Button JoinButton;
    [SerializeField] private Button CreateButton;

    private void Awake()
    {
        GetAppearence();

        saveButton.onClick.AddListener(() =>
        {
            SaveAppearence();
            SaveToPhotonProperties();
        });

        JoinButton.onClick.AddListener(() =>
        {
            SaveAppearence();
            SaveToPhotonProperties();
        });

        CreateButton.onClick.AddListener(() =>
        {
            SaveAppearence();
            SaveToPhotonProperties();
        });

    }

    public void GetAppearence()
    {
        PlayFabClientAPI.GetUserData(new GetUserDataRequest(), OnDataReceived, OnError);
    }

    private void OnDataReceived(GetUserDataResult result)
    {
        Debug.Log("Received user data");
        if(result.Data != null)
        {
            if (result.Data.ContainsKey("Body") && result.Data.ContainsKey("Colour") && result.Data.ContainsKey("Hat"))
            {
                string savedBodyType = result.Data["Body"].Value;
                string savedColour = result.Data["Colour"].Value;
                string savedHat = result.Data["Hat"].Value;
                characterCustomiser.SetAppearence(savedBodyType, savedColour, savedHat);
            }
            else
            {
                characterCustomiser.Default();
                Debug.Log("Player data not complete");
            }
        }
    }

    public void SaveAppearence()
    {
        var request = new UpdateUserDataRequest
        {
            Data = new Dictionary<string, string>
            {
                {"Body", characterCustomiser.GetBodyText() },
                {"Colour", characterCustomiser.GetColourText() },
                {"Hat", characterCustomiser.GetHatText() }
            }
        };

        PlayFabClientAPI.UpdateUserData(request, OnDataSend, OnError);
    }
    // Save to photon
    public void SaveToPhotonProperties()
    {
        Hashtable customProps = new Hashtable
        {
            {"Body", characterCustomiser.GetBodyText() },
            { "Colour", characterCustomiser.GetColourText() },
            {"Hat", characterCustomiser.GetHatText() }
        };

        PhotonNetwork.LocalPlayer.SetCustomProperties(customProps);
    }

    private void OnDataSend(UpdateUserDataResult result)
    {
        Debug.Log("Successful user data send!");
    }

    private void OnError(PlayFabError error)
    {
        Debug.Log("Error");
    }

}
