using Photon.Pun;
using UnityEngine;

public class ArenaSounds : MonoBehaviour
{
    private PhotonView PV;
    private GunController gunController;

    private void Awake()
    {
        PV = GetComponent<PhotonView>();
        gunController = GetComponent<GunController>();
    }

    private void OnEnable()
    {
        // SUBSCRIBE TO EVENTS
        if(gunController != null)
        {
            //gunController.GetEquippedWeapon().OnShootWeapon += Gun_OnShootWeapon;
        }
    }

    private void OnDisable()
    {
        // UNSUBSCRIBE FROM EVENTS
        if(gunController != null)
        {
            //gunController.GetEquippedWeapon().OnShootWeapon -= Gun_OnShootWeapon;
        }
    }

    #region Events
    private void Gun_OnShootWeapon(object sender, System.EventArgs e)
    {
        PV.RPC(nameof(RPC_PlayShootSound), RpcTarget.All);
    }
    #endregion

    [PunRPC]
    private void RPC_PlayShootSound()
    {
        AudioManager.Instance.PlayShootSound();
    }
}
