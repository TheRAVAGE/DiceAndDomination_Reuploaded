using Photon.Pun;
using System;
using System.Collections;
using UnityEngine;

public class ArenaHealth : MonoBehaviour
{
    public event Action OnDeath;
    public event EventHandler OnPlayerHit;

    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    public float CurrentHealth => currentHealth;

    [SerializeField] private HealthBar healthBar;
    private PhotonView PV;
    private bool isAlive = true;
    public bool IsAlive => isAlive;

    private float originalMaxHealth;
    private Coroutine healthBoostCoroutine;

    private void Awake()
    {
        PV = GetComponent<PhotonView>();
    }

    private void OnEnable()
    {
        currentHealth = maxHealth;
        healthBar?.SetMaxHealth(maxHealth);
        isAlive = true;
    }

    [PunRPC]
    public void RPC_TakeDamage(float damage)
    {
        if (!PV.IsMine || !IsAlive) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        PV.RPC(nameof(RPC_SetHealth), RpcTarget.All, currentHealth);

        if(currentHealth <= 0)
        {
            isAlive = false;
            OnDeath?.Invoke();
        }
        OnPlayerHit?.Invoke(this, EventArgs.Empty);
    }

    [PunRPC]
    public void RPC_SetHealth(float health)
    {
        if (!isAlive) return;
        healthBar?.SetHealth(health);

        currentHealth = health;
    }

    [PunRPC]
    private void RPC_Die()
    {
        isAlive = false;
        OnDeath?.Invoke();

        if (PV.IsMine)
        {
            PV.RPC(nameof(DestroySelf), RpcTarget.All);
        }
    }

    [PunRPC]
    void DestroySelf()
    {
        if (PV != null && PV.IsMine)
        {
            PV.RPC(nameof(RPC_SetObjectActive), RpcTarget.All, false);
        }
    }

    [PunRPC]
    private void RPC_SetObjectActive(bool isActive)
    {
        //gameObject.SetActive(isActive);
    }

    public void StartHealthBoost(float multiplier, float duration)
    {
        if(healthBoostCoroutine != null)
        {
            StopCoroutine(healthBoostCoroutine);
        }
        healthBoostCoroutine = StartCoroutine(ApplyHealthMultiplier(multiplier, duration));
    }


    private IEnumerator ApplyHealthMultiplier(float multiplier, float duration)
    {
        originalMaxHealth = maxHealth;
        maxHealth = originalMaxHealth * multiplier;

        // Boost current health
        currentHealth = Mathf.Min(currentHealth + (maxHealth - originalMaxHealth), maxHealth);
        PV.RPC(nameof(RPC_SetHealth), RpcTarget.All, currentHealth);
        healthBar?.SetMaxHealth(maxHealth);

        yield return new WaitForSeconds(duration);

        // Revert max health
        maxHealth = originalMaxHealth;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        PV.RPC(nameof(RPC_SetHealth), RpcTarget.All, currentHealth);
        healthBar?.SetMaxHealth(maxHealth);

        healthBoostCoroutine = null;
    }
}
