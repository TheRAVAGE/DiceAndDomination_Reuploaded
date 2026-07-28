using System.Collections;
using TMPro;
using UnityEngine;
using Photon.Pun;

public class BattleUI : MonoBehaviour
{
    [SerializeField] private GameObject battleStartContainer;
    [SerializeField] private TextMeshProUGUI winnerText;
    [SerializeField] private TextMeshProUGUI competitorsText;

    private Animator animator;
    private PhotonView PV;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        PV = GetComponent<PhotonView>();
    }

    private void Start()
    {
        battleStartContainer.SetActive(false);

        ModeSwitchManager.Instance.OnStartBattle += ModeSwitchManager_OnStartBattle;

        ModeSwitchManager.Instance.OnBattleManagerCreated += (bm) =>
        {
            bm.OnBattleWinner += BattleUI_OnBattleWinner;
        };
    }

    private void OnDestroy()
    {
        ModeSwitchManager.Instance.OnStartBattle -= ModeSwitchManager_OnStartBattle;

        ModeSwitchManager.Instance.OnBattleManagerCreated -= (bm) =>
        {
            bm.OnBattleWinner += BattleUI_OnBattleWinner;
        };
    }

    #region Events
    private void BattleUI_OnBattleWinner(object sender, BattleManager.OnBattleWinnerEventArgs e)
    {
        PV.RPC(nameof(RPC_ShowBattleWinner), RpcTarget.All, e.winnerNickname);
    }

    private void ModeSwitchManager_OnStartBattle(object sender, ModeSwitchManager.OnBattleEventArgs e)
    {
        PV.RPC(nameof(RPC_ShowBattleStart), RpcTarget.All, e.ownerNickname, e.challengerNickname);
    }
    #endregion

    #region RPCs
    [PunRPC]
    private void RPC_ShowBattleStart(string ownerNickname, string challengerNickname)
    {
        competitorsText.text = ownerNickname + " VS " + challengerNickname;
        animator.SetTrigger("OnStartBattle");
        AudioManager.Instance.PlayStartBattleSound();
    }
    [PunRPC]
    private void RPC_ShowBattleWinner(string winnerNickname)
    {
        winnerText.text = winnerNickname.ToString() + " Wins!";
        StartCoroutine(ShowWinnerText());
    }
    #endregion

    #region Show and Hide Functions

    private IEnumerator ShowWinnerText()
    {
        winnerText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        winnerText.gameObject.SetActive(false);
    }
    #endregion
}
