using System.Collections;
using UnityEngine;

public class ArenaPlayer : MonoBehaviour 
{

    [SerializeField] private float playerMaxHealth = 100f;
    [SerializeField] private float playerBaseDamage = 5f;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float dashSpeed = 30f;
    [SerializeField] private float dashTimeResetValue = 0.1f;
    [SerializeField] private float dashCooldownResetValue = 2f;
    //Gives access to the editor for testing  while being private

    private float dashCooldown = 0f;
    private float dashTime = 0f;
    private float playerCurrentHealth = 0f;
    public float playerCurrentDamage = 0f;
    private float bulletDamageRecieved;
    private bool isDashing = false;
    private bool isSlow = false;
    private float baseMoveSpeed;

    private Vector2 inputVector;
    
    private Rigidbody rigidBody;
    private GunController gunController;

    public HealthBar healthBar;

    private new Renderer renderer;
    private Color originalColor;

    void Awake() {
        rigidBody = GetComponent<Rigidbody>();
        gunController = GetComponentInChildren<GunController>();
    }

    void Start() {
        Debug.Log("Arena Player Controller Activated");
        playerCurrentHealth = playerMaxHealth;
        healthBar.SetMaxHealth(playerMaxHealth);
        playerCurrentDamage = playerBaseDamage;
        baseMoveSpeed = moveSpeed;
        renderer = GetComponentInChildren<Renderer>();
        if (renderer != null) {
            originalColor = renderer.material.color;
        }

        GameInput.Instance.OnDashPerformed += GameInput_OnDashPerformed;
    }

    private void GameInput_OnDashPerformed(object sender, System.EventArgs e)
    {
        Dash();
    }

    private void Update() 
    {
        
        inputVector = GameInput.Instance.GetMovementVectorNormalized();

        // Shooting
        Fire();

        // Dash Reset
        DashTimeReset();
    }

    private void FixedUpdate() 
    {
        // Movement using rigidbody
        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y);
        Vector3 moveAmount = moveDir * Time.fixedDeltaTime * moveSpeed;

        rigidBody.MovePosition(rigidBody.position + moveAmount);
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.tag == "Bullet" && isDashing == false) {
            Projectile projectile = other.gameObject.GetComponent<Projectile>();
            bulletDamageRecieved = projectile.GetProjectileDamage();
            Debug.Log($"Dummy recieved Bullet Damage: {bulletDamageRecieved}");
            TakeDamage(bulletDamageRecieved);
            Destroy(projectile.gameObject);
        } else if (other.gameObject.tag == "TurretBullet" && isDashing == false) {
            TurretProjectile turretProjectile = other.gameObject.GetComponent<TurretProjectile>();
            bulletDamageRecieved = turretProjectile.GetProjectileDamage();
            Debug.Log($"Dummy recieved Bullet Damage: {bulletDamageRecieved}");
            TakeDamage(bulletDamageRecieved);
            Destroy(turretProjectile.gameObject);
        } else if (other.gameObject.tag == "MortarProjectile" && isDashing == false && isSlow==false) {
            MortarProjectile mortarProjectile = other.gameObject.GetComponent<MortarProjectile>();
            ApplySlow(mortarProjectile.GetSlowAmount(), mortarProjectile.GetSlowDuration());
            Debug.Log($"Player is Slowed");
            Destroy(mortarProjectile.gameObject);
        }
    }

    private void Dash() {
        Vector2 moveInput = GameInput.Instance.GetMovementVectorNormalized();
        Vector2 dashVector = moveInput.normalized;

        //Triggering the dash
        if ((dashVector.x != 0 || dashVector.y != 0) && dashCooldown <= 0) {
            dashCooldown = dashCooldownResetValue;
            dashTime = 0;
            Vector3 dashDir = new Vector3(dashVector.x, 0f, dashVector.y);
            rigidBody.AddForce(dashDir * dashSpeed, ForceMode.Impulse);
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
            isDashing = false;
        }
    }

    public void Fire () {
        if (GameInput.Instance.GetFirePressed())
        {
            //Attack Input
            gunController.Fire();
        }
    }
    public float SetCurrentDamage() {
        return playerCurrentDamage;
    }

    private void TakeDamage(float damage) {

        // Only the local clone should reduce its own HP
        playerCurrentHealth -= damage;
        healthBar.SetHealth(playerCurrentHealth);
        Debug.Log($"Player Health: {playerCurrentHealth}");
        if (playerCurrentHealth <= 0) {
            Die();
        }
    }

    private void Die() {
        Debug.Log("Player Died");
        Gun gun = gameObject.GetComponentInChildren<Gun>();
        if (gun != null) {
            Destroy(gun.gameObject);
        }
        Destroy(gameObject);
    }
    public void ApplySlow(float slowAmount, float duration) {
        StopCoroutine("SlowCoroutine");
        StartCoroutine(SlowCoroutine(slowAmount, duration));
    }
    private IEnumerator SlowCoroutine(float slowAmount, float duration) {
        baseMoveSpeed = moveSpeed;
        isSlow = true;
        moveSpeed *= (1 - slowAmount); // slowAmount = 0.3 → 30% slow
        if (renderer != null) {
            Color tintedColor = renderer.material.color;
            tintedColor = Color.Lerp(tintedColor, Color.blue, 0.2f); // 20% blue tint
            renderer.material.color = tintedColor;
        }
        yield return new WaitForSeconds(duration);
        moveSpeed = baseMoveSpeed;
        isSlow = false;
        if (renderer != null) {
            renderer.material.color = originalColor;
        }
    }
}


