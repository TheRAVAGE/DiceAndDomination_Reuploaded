using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using System.Collections;

public class PlayerController : MonoBehaviourPunCallbacks
{
    public static Dictionary<int, PlayerController> ControllerByActorId = new();
    public int ActorId => photonView.OwnerActorNr;

    [Header("Player Modes")]
    public GameObject arenaPlayer;
    public GameObject boardPlayer;

    public ArenaHealth arenaHealth;
    public GameObject healthbar;
    public GameObject crosshair;

    private PhotonView PV;
    private PlayerVisuals visuals;

    private void Awake()
    {
        PV = GetComponent<PhotonView>();
        visuals = GetComponent<PlayerVisuals>();

        //register current controller
        if (!ControllerByActorId.ContainsKey(ActorId))
        {
            ControllerByActorId.Add(ActorId, this);
        }
    }

    private void OnDestroy()
    {
        if (ControllerByActorId.ContainsKey(ActorId))
        {
            ControllerByActorId.Remove(ActorId);
        }
    }

    private void Start()
    {
        if (!PV.IsMine)
        {
            Destroy(arenaPlayer.GetComponent<Rigidbody>());
            Destroy(crosshair);
        } 

        ApplyAppearance();
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (PhotonNetwork.IsMasterClient)
            {
                ModeSwitchManager.Instance.EndBattle();
                Debug.Log("Is master client, RPC_RequestEndBattle ");
            }
            else 
            {
                PhotonView modePv = ModeSwitchManager.Instance.photonView;
                modePv.RPC("RPC_RequestEndBattle", RpcTarget.MasterClient);
                Debug.Log("Not mater client, RPC_RequestEndBattle ");
            }
        }
    }


    // --- New Unified Mode Switch ---
    public void SwitchMode(bool toArena)
    {
        if (arenaPlayer == null || boardPlayer == null) return;
        TurnManager.Instance.IsPaused = toArena;
        Debug.Log("[TurnManager] IsPaused = " + TurnManager.Instance.IsPaused);

        arenaPlayer.SetActive(toArena);
        boardPlayer.SetActive(!toArena);

        PhotonView arenaView = arenaPlayer.GetComponent<PhotonView>();
        PhotonView boardView = boardPlayer.GetComponent<PhotonView>();

        var arenaSync = arenaPlayer.GetComponent<PhotonTransformView>();
        var boardSync = boardPlayer.GetComponent<PhotonTransformView>();
        if (arenaSync != null) arenaSync.enabled = toArena;
        if (boardSync != null) boardSync.enabled = !toArena;

        if (photonView.Owner == PhotonNetwork.LocalPlayer)
        {
            if (toArena && arenaView != null && !arenaView.IsMine)
                arenaView.TransferOwnership(photonView.Owner);
            else if (!toArena && boardView != null && !boardView.IsMine)
                boardView.TransferOwnership(photonView.Owner);
        }
    }

    [PunRPC]
    public void SwitchModeRPC(bool toArena)
    {
        SwitchMode(toArena);
    }

    [PunRPC]
    public void SetArenaPosition(int index)
    {
        Transform point = ModeSwitchManager.GetSpawnPointForRole((ArenaRole)index);
        if (point != null)
        {
            StartCoroutine(DelaySetPosition(point, index));
        }
    }

    private IEnumerator DelaySetPosition(Transform point, int index)
    {
        yield return null;

        if (!arenaPlayer.activeSelf)
        {
            arenaPlayer.SetActive(true);
            boardPlayer.SetActive(false);
        }

        arenaPlayer.transform.position = point.position;
        arenaPlayer.transform.rotation = point.rotation;

        Debug.Log($"[PlayerController] Set {photonView.Owner.NickName} Arena location {index}: {point.position}");
        SetupWeaponByRole((ArenaRole)index);
    }

    public static PlayerController GetByActorId(int actorId)
    {
        ControllerByActorId.TryGetValue(actorId, out var controller);
        return controller;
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

            visuals.SetAppearanceForBoardPlayer(body, colour, hat);
            visuals.SetAppearanceForArenaPlayer(body, colour, hat);
        }
    }

    public override void OnPlayerPropertiesUpdate(Player targetPlayer, ExitGames.Client.Photon.Hashtable changedProps)
    {
        if (targetPlayer == photonView.Owner)
        {
            ApplyAppearance();
        }
    }

    private void SetupWeaponByRole(ArenaRole role)
    {
        GunController gunController = arenaPlayer.GetComponent<GunController>();

        // Add weapon equipping  and UI based on role
        bool isSpectator = (role == ArenaRole.Spectator1 || role == ArenaRole.Spectator2);

        if (isSpectator)
        {
            gunController.EquipSpectatorWeapon();
        }
        else
        {
            gunController.EquipBattleWeapon();
        }

        arenaHealth.enabled = !isSpectator;
        healthbar.SetActive(!isSpectator);
    }

}
