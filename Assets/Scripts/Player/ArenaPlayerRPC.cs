using System;
using System.Collections;
using Photon.Pun;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(TrailRenderer))]
public class ArenaPlayerRPC : MonoBehaviourPunCallbacks
{
    public static event Action<int> OnPlayerDied;

    [SerializeField] private float playerBaseDamage = 25f;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float dashSpeed = 30f;
    [SerializeField] private float dashTimeResetValue = 0.1f;
    [SerializeField] private float dashCooldownResetValue = 2f;

    private float dashCooldown = 0f;
    private float dashTime = 0f;
    public float playerCurrentDamage = 0f;
    private float bulletDamageRecieved;
    private bool isDashing = false;
    private bool isSlow = false;
    private float baseMoveSpeed;
    private new Renderer renderer;
    private Color originalColor;

    public int ActorId => photonView.OwnerActorNr;
    public float CurrentHp => arenaHealth != null ? arenaHealth.CurrentHealth : 0f;
    public bool IsAlive => arenaHealth != null && arenaHealth.IsAlive;

    private Vector2 inputVector;
    private Rigidbody rigidBody;
    private Material playerMaterial;
    private TrailRenderer trail;
    private Color trailStartColor;
    private Color trailEndColor;
    private Color tintedColor;
    private Color tintedEndColor;
    private PhotonView PV;
    private GunController gunController;

    private float originalMoveSpeed;
    private Coroutine speedPowerUpCoroutine;

    private float originalBulletDamage;
    private Coroutine damageBoostCoroutine;

    private bool isFiring = false;

    private ArenaHealth arenaHealth;

    void Awake() {
        PV = GetComponent<PhotonView>();
        rigidBody = GetComponent<Rigidbody>();
        gunController = GetComponent<GunController>();
        trail = GetComponent<TrailRenderer>();
        playerMaterial = GetComponent<Material>();

        arenaHealth = GetComponent<ArenaHealth>();
        if (arenaHealth != null)
        {
            // From ArenaHealth, raise the OnPlayerDied event
            arenaHealth.OnDeath += () =>
            {
                OnPlayerDied?.Invoke(ActorId);
            };
        }
    }

    public override void OnEnable()
    {
        playerCurrentDamage = playerBaseDamage;
    }

    private void Start() {
        playerCurrentDamage = playerBaseDamage;
        trail.time = dashTimeResetValue;
        renderer = GetComponentInChildren<Renderer>();
        if (renderer != null) {
            originalColor = renderer.material.color;
        }
        if (playerMaterial != null) {
            trailStartColor = playerMaterial.color;
            trailEndColor = new Color(trailStartColor.r, trailStartColor.g, trailStartColor.b, 0f);
            originalColor = playerMaterial.color;
            tintedEndColor = new Color(originalColor.r, originalColor.g, originalColor.b + 0.35f, 1f); ;
        }

        GameInput.Instance.OnDashPerformed += GameInput_OnDashPerformed;
    }

    private void GameInput_OnDashPerformed(object sender, System.EventArgs e) {
        if (!PV.IsMine) return;
        Dash();
    }

    private void Update() {
        if (!PV.IsMine) return;
        if (!arenaHealth.IsAlive) return;
 
        inputVector = GameInput.Instance.GetMovementVectorNormalized();

        // Shooting
        Fire();

        // Dash Reset
        DashTimeReset();
    }

    private void FixedUpdate() {
        if (!PV.IsMine) return;
        if (!IsAlive) return;

        // Movement using rigidbody
        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y);
        Vector3 moveAmount = moveDir * Time.fixedDeltaTime * moveSpeed;

        rigidBody.MovePosition(rigidBody.position + moveAmount);
    }

    void OnTriggerEnter(Collider other) {
        if (!IsAlive) return; 
        if (other.gameObject.tag == "Bullet" && isDashing == false) 
        {
            if(arenaHealth.isActiveAndEnabled)
            {
                Projectile projectile = other.gameObject.GetComponent<Projectile>();
                bulletDamageRecieved = projectile.GetProjectileDamage();

                PV.RPC(nameof(arenaHealth.RPC_TakeDamage), RpcTarget.All, bulletDamageRecieved);
            }
        } 
        else if (other.gameObject.tag == "TurretBullet" && isDashing == false) 
        {
            if(arenaHealth.isActiveAndEnabled)
            {
                TurretProjectile turretProjectile = other.gameObject.GetComponent<TurretProjectile>();
                bulletDamageRecieved = turretProjectile.GetProjectileDamage();

                PV.RPC(nameof(arenaHealth.RPC_TakeDamage), RpcTarget.All, bulletDamageRecieved);
            }

        } 
        else if (other.gameObject.tag == "MortarProjectile" && isDashing == false && isSlow == false) 
        {
            MortarProjectile mortarProjectile = other.gameObject.GetComponent<MortarProjectile>();
            //PV.RPC(nameof(RPC_ApplySlow), RpcTarget.All, mortarProjectile.GetSlowAmount(), mortarProjectile.GetSlowDuration());
        }
    }

    private void Dash() {
        Vector2 moveInput = GameInput.Instance.GetMovementVectorNormalized();
        Vector2 dashVector = moveInput.normalized;

        //Triggering the dash
        if ((dashVector.x != 0 || dashVector.y != 0) && dashCooldown <= 0 && isSlow==false) {
            dashCooldown = dashCooldownResetValue;
            dashTime = 0;
            Vector3 dashDir = new Vector3(dashVector.x, 0f, dashVector.y);
            rigidBody.AddForce(dashDir * dashSpeed, ForceMode.Impulse);
            trail.startColor = trailStartColor;
            trail.endColor = trailEndColor;
            trail.enabled = true;
            isDashing = true;
        }
    }
    private void DashTimeReset() {

        //Manage Cooldown for the dash
        if (dashCooldown > 0) {
            dashCooldown -= Time.deltaTime;
            //Debug.Log($"Dash Cooldown: {dashCooldown}");
        }

        //Manage the dash time
        if (dashTime < dashTimeResetValue) {
            dashTime += Time.deltaTime;
        } else if (dashTime >= dashTimeResetValue) {
            rigidBody.velocity = Vector3.zero;
            trail.enabled = false;
            isDashing = false;
        }
    }

    public void Fire() {
        if (GameInput.Instance.GetFirePressed()) {

            gunController.Fire();
        }
    }
    public float SetCurrentDamage() {
        return playerCurrentDamage;
    }

    [PunRPC]
    public void RPC_ApplyKnockback(Vector3 force)
    {
        if(rigidBody != null)
        {
            rigidBody.AddForce(force, ForceMode.Impulse);
        }
    }

    [PunRPC]
    public void RPC_ApplySlow(float slowAmount, float duration) {
        StopCoroutine("SlowCoroutine");
        StartCoroutine(SlowCoroutine(slowAmount, duration));
    }
    private IEnumerator SlowCoroutine(float slowAmount, float duration) {
        
        baseMoveSpeed = moveSpeed;
        isSlow = true;
        moveSpeed *= (1 - slowAmount);
        if (renderer != null) {
            tintedColor = Color.Lerp(originalColor, tintedEndColor, 0.2f); 
            renderer.material.color = tintedColor;
        }
        yield return new WaitForSeconds(duration);
        moveSpeed = baseMoveSpeed;
        isSlow = false;
        if (renderer != null) {
            renderer.material.color = originalColor;
        }
    }

    [PunRPC]
    public void RPC_ApplyPowerUp(int rawType, float duration)
    {
        if (!IsAlive) return;
        ApplyPowerUp((PowerUpType)rawType, duration);
    }

    //power up setting
    public void ApplyPowerUp(PowerUpType type, float duration)
    {
        float multiplier = 1f;

        switch (type)
        {
            // SPEED BOOST
            case PowerUpType.SpeedBoostI:
                multiplier = 1.2f;
                Debug.Log($"[{ActorId}] Gain SpeedBoost I (20% speed) — {duration}s");
                if (speedPowerUpCoroutine != null)
                {
                    StopCoroutine(speedPowerUpCoroutine);
                }
                speedPowerUpCoroutine = StartCoroutine(ApplySpeedMultiplier(multiplier, duration));
                break;
            case PowerUpType.SpeedBoostII:
                multiplier = 1.3f;
                Debug.Log($"[{ActorId}] Gain SpeedBoost II (30% speed) — {duration}s");
                if (speedPowerUpCoroutine != null)
                {
                    StopCoroutine(speedPowerUpCoroutine);
                }
                speedPowerUpCoroutine = StartCoroutine(ApplySpeedMultiplier(multiplier, duration));
                break;
            case PowerUpType.SpeedBoostIII:
                multiplier = 1.4f;
                Debug.Log($"[{ActorId}] Gain SpeedBoost III (40% speed) — {duration}s");
                if (speedPowerUpCoroutine != null)
                {
                    StopCoroutine(speedPowerUpCoroutine);
                }
                speedPowerUpCoroutine = StartCoroutine(ApplySpeedMultiplier(multiplier, duration));
                break;

            // DAMAGE REDUCTION
            case PowerUpType.DamageReductionI:
                Debug.Log($"[{ActorId}] Gain DamageReduction I (‑20% dmg) — {duration}s");
                break;
            case PowerUpType.DamageReductionII:
                Debug.Log($"[{ActorId}] Gain DamageReduction II (‑30% dmg) — {duration}s");
                break;
            case PowerUpType.DamageReductionIII:
                Debug.Log($"[{ActorId}] Gain DamageReduction III (‑40% dmg) — {duration}s");
                break;

            // DAMAGE BOOST
            case PowerUpType.DamageBoostI:
                multiplier = 1.3f;
                Debug.Log($"[{ActorId}] Gain DamageBoost I (+30% dmg) — {duration}s");
                if (damageBoostCoroutine != null)
                {
                    StopCoroutine(damageBoostCoroutine);
                }
                damageBoostCoroutine = StartCoroutine(ApplyDamageBoostMultiplier(multiplier, duration));
                break;
            case PowerUpType.DamageBoostII:
                multiplier = 1.4f;
                Debug.Log($"[{ActorId}] Gain DamageBoost II (+40% dmg) — {duration}s");
                if (damageBoostCoroutine != null)
                {
                    StopCoroutine(damageBoostCoroutine);
                }
                damageBoostCoroutine = StartCoroutine(ApplyDamageBoostMultiplier(multiplier, duration));
                break;
            case PowerUpType.DamageBoostIII:
                multiplier = 1.5f;
                Debug.Log($"[{ActorId}] Gain DamageBoost III (+50% dmg) — {duration}s");
                if (damageBoostCoroutine != null)
                {
                    StopCoroutine(damageBoostCoroutine);
                }
                damageBoostCoroutine = StartCoroutine(ApplyDamageBoostMultiplier(multiplier, duration));
                break;

            case PowerUpType.ExtraHealthI:
                multiplier = 1.3f;
                Debug.Log($"[{ActorId}] Gain ExtraHealth I (+30 HP) — {duration}s");
                arenaHealth.StartHealthBoost(multiplier, duration);
                break;
            
            // EXTRA HEALTH
            case PowerUpType.ExtraHealthII:
                multiplier = 1.4f;
                Debug.Log($"[{ActorId}] Gain ExtraHealth II (+40 HP) — {duration}s");
                arenaHealth.StartHealthBoost(multiplier, duration);
                break;
            case PowerUpType.ExtraHealthIII:
                multiplier = 1.5f;
                Debug.Log($"[{ActorId}] Gain ExtraHealth III (+50 HP) — {duration}s");
                arenaHealth.StartHealthBoost(multiplier, duration);
                break;
            
            // GOD MODE
            case PowerUpType.GodMode:
                Debug.Log($"[{ActorId}] Gain GOD MODE (100% DR) — {duration}s");
                break;

            default:
                Debug.Log($"[{ActorId}] No power‑up.");
                break;
        }
    }

    #region MULTIPLIERS
    private IEnumerator ApplySpeedMultiplier(float multiplier, float duration)
    {
        originalMoveSpeed = moveSpeed;
        moveSpeed = originalMoveSpeed * multiplier;

        yield return new WaitForSeconds(duration);

        moveSpeed = originalMoveSpeed;
        speedPowerUpCoroutine = null;
    }

    private IEnumerator ApplyDamageBoostMultiplier(float multiplier, float duration)
    {
        originalBulletDamage = playerCurrentDamage;
        playerCurrentDamage = originalBulletDamage * multiplier;

        yield return new WaitForSeconds(duration);

        playerCurrentDamage = originalBulletDamage;
        damageBoostCoroutine = null;
    }

    private IEnumerator ApplyDamageReductionMultiplier()
    {
        yield return null;
    }
    #endregion



}