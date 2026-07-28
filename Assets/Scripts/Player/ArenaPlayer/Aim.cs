using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Aim : MonoBehaviour
{
    public static Aim Instance { get; private set; }

    [SerializeField] private Transform weaponPosition;
    public Transform WeaponPosition => weaponPosition;

    [SerializeField] private RectTransform crosshairUI;
    public RectTransform CrosshairUI => crosshairUI;

    [SerializeField] private Transform arenaPlayerTransform;
    public Transform ArenaPlayerTransform => arenaPlayerTransform;

    private PhotonView PV;

    private void Awake()
    {
        PV = GetComponent<PhotonView>();

        if (!PV.IsMine)
        {
            enabled = false;
            return;
        }

        Instance = this;
    }
}
