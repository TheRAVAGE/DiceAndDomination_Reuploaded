using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {  get; private set; }

    private string playerName;
    private string loggedInPlayfabID;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AssignPlayerData(string name, string id)
    {
        playerName = name;
        loggedInPlayfabID = id;
    }

    public string GetPlayerName()
    {
        return playerName;
    }

    public string GetPlayerID()
    {
        return loggedInPlayfabID;
    }
}
