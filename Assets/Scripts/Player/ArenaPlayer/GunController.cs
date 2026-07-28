using UnityEngine;
using Photon.Pun;
using System.IO;

public class GunController : MonoBehaviour
{
    public Transform weaponHold;
    [SerializeField] private AimController aimController;
    [SerializeField] private GameObject battleCanvas;

    private float playerDamage;
    private ArenaPlayerRPC player;
    private GameObject equippedGun;

    private Gun equippedGunScript;
    private PhotonView PV;

    void Awake() {
        player = GetComponentInParent<ArenaPlayerRPC>();
        PV = GetComponent<PhotonView>();
    }

    private void Start()
    {
        // Default - Spawns the battle weapon (can be overriden by EquipSpectatorWeapon())
        EquipBattleWeapon();
    }

    // Functions to call when switching
    public void EquipBattleWeapon()
    {
        if (PV.IsMine)
        {
            EquipWeapon(Path.Combine("PhotonPrefabs", "BattleWeapon"));
        }
    }

    public void EquipSpectatorWeapon()
    {
        if (PV.IsMine)
        {
            EquipWeapon(Path.Combine("PhotonPrefabs", "SpectatorWeapon"));
        }
    }

    public void EquipWeapon(string gunToEquip)
    {
        if (equippedGun != null && equippedGun.GetComponent<PhotonView>().IsMine)
        {
            PhotonNetwork.Destroy(equippedGun.gameObject);
        }
        equippedGun = PhotonNetwork.Instantiate(gunToEquip, weaponHold.position, weaponHold.rotation) as GameObject;
        equippedGun.transform.parent = weaponHold.transform;

        equippedGunScript = equippedGun.GetComponent<Gun>();

    }

    public void Fire() {
        if (equippedGunScript != null) {

            playerDamage = player.playerCurrentDamage;
            equippedGunScript.Fire(playerDamage);
        }
    }

    public Transform GetWeaponHold()
    {
        return weaponHold;
    }

    /*public Gun GetEquippedWeapon()
    {
        return equippedWeapon;
    }*/
}
