using UnityEngine;
using System.Collections;
using Photon.Pun;
using Game.Board;
using System;
using Photon.Realtime;
using Unity.VisualScripting;

public class BoardPlayer : MonoBehaviourPunCallbacks
{
    public event EventHandler OnBoardMove;

    int routePosition;
    public int rolledNumber;
    bool isMoving;
    private PhotonView PV;

    public static event Action<TileVisualizer> OnPlayerLandedTile;
    public static event Action<Player> OnPassedStartTile;

    private void Awake()
    {
        PV = GetComponent<PhotonView>();
    }

    void Start()
    {
        Debug.Log("Board Player Controller Activated");

        DiceManager.OnDiceRolled += OnDiceRolled;

        InstantiateMoney();
    }

    void InstantiateMoney()
    {
        if (PV.IsMine)
        {
            PlayerMoneyManager.InitLocalPlayerMoney();
        }
    }

    void OnDestroy()
    {
        DiceManager.OnDiceRolled -= OnDiceRolled;
    }

    void OnDiceRolled(int number)
    {
        if (!isMoving && PV.IsMine)
        {
            rolledNumber = number;
            Debug.Log("Chess received dice roll: " + rolledNumber);
            StartCoroutine(MoveOnBoard());
        }
    }

    private IEnumerator MoveOnBoard()
    {
        if (isMoving) yield break;
        isMoving = true;

        var route = RoomManager.Instance.GetCurrentRoute();
        int totalTiles = route.childTileList.Count;

        while (rolledNumber > 0)
        {
            //update position
            int previousPosition = routePosition;
            routePosition = (routePosition + 1) % totalTiles;

            //reward money
            if (previousPosition > routePosition)
            {
                PlayerMoneyManager.RewardMoney(PhotonNetwork.LocalPlayer);
                OnPassedStartTile?.Invoke(PhotonNetwork.LocalPlayer);
            }

            Vector3 nextPos = route.childTileList[routePosition].position;
            OnBoardMove?.Invoke(this, EventArgs.Empty);

            //wait after finishing movement
            while (MoveToNextTile(nextPos)) { yield return null; }

            yield return new WaitForSeconds(0.1f);
            rolledNumber--;
        }

        isMoving = false;
        GetCurrentTileInfo();
    }

    /// <summary>
    /// Get Tile information and display UI
    /// </summary>
    void GetCurrentTileInfo()
    {
        if (PV.IsMine)
        {
            // get current tile's transform
            Transform currentTileTransform = RoomManager.Instance.GetCurrentRoute().childTileList[routePosition];
            // get current tile's TileVisualizer 
            TileVisualizer visualizer = currentTileTransform.GetComponent<TileVisualizer>();

            OnPlayerLandedTile?.Invoke(visualizer);
        }
    }

    bool MoveToNextTile(Vector3 goal)
    {
        Vector3 currentPosition = transform.position;

        // Keeps the y position the same
        goal.y = currentPosition.y;

        transform.position = Vector3.MoveTowards(currentPosition, goal, 15f * Time.deltaTime);
        return goal != transform.position;
    }
}
