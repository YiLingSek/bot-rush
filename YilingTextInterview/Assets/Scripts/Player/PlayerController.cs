using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : Entity
{
    [Header("Dash Ability")]
    [SerializeField] private float dashCooldownTime = 2f;
    private bool canUseDash = true;

    [Header("Movement")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.2f;

    [Header("Shooting")]
    [SerializeField] private Entity projectilePrefab;
    [SerializeField] private Quaternion bulletOffset = Quaternion.Euler(0, 0f, 0);

    [Header("Character")]
    [SerializeField] private Quaternion characterOffset = Quaternion.Euler(0, 55f, 0);
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private Transform firePoint;
    private Animator animator;
    private IPlayerState currentState;

    [Header("References")]
    [SerializeField] private PowerUpManager powerUpManager;
    [SerializeField] private PowerUpsSO dashPowerUp;
    public static event Action<PowerUpsSO> OnPowerUpTriggered;

    public Animator Animator => animator;

    private CharacterController controller;
    private Camera mainCamera;
    private Vector2 moveInput;
    private Vector2 mousePos;
    private Vector3 dashDirection;
    private Quaternion lockedRotation;

    private Quaternion playerCurrentDirection;
    private bool isDashing;
    private float dashTimer;
    private float baseSpeed;
    private float baseAttackDamage;
    private float baseAttackSpeed;

    public static PlayerController Instance;

    public event Action<float> OnInjured; // will return player current health
    public event Action OnPlayerDead; //game over

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    protected override void Start()
    {
        base.Start();

        controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;
        animator = GetComponent<Animator>();

        baseSpeed = speed;
        baseAttackDamage = attackDamage;
        baseAttackSpeed = attackSpeed;

        if (dashPowerUp != null && powerUpManager != null)
        {
            // Create a special version of the dash powerup data for permanent display
            StartCoroutine(AddDashAbilityAtStart());
        }

        ChangeState(new IdleState());
    }

    protected override void Update()
    {
        base.Update();

        if (isDashing)
        {
            HandleDash();
        }
        else
        {
            HandleMovement();
            HandleInput();
            HandleAiming();
        }

        currentState?.Update();
    }

    private void HandleInput()
    {
        if (moveInput != Vector2.zero && !(currentState is RunState))
            ChangeState(new RunState());
        else if (moveInput == Vector2.zero && !(currentState is IdleState))
            ChangeState(new IdleState());
    }

    public void ChangeState(IPlayerState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter(this);
    }

    private void HandleMovement()
    {
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);
        controller.SimpleMove(move * speed);
    }

    private void HandleAiming()
    {
        Ray ray = mainCamera.ScreenPointToRay(mousePos);
        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            Vector3 direction = hitPoint - transform.position;
            direction.y = 0;

            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation * characterOffset,
                    Time.deltaTime * rotationSpeed
                );
                playerCurrentDirection = targetRotation;
            }
        }
    }

    private IEnumerator AddDashAbilityAtStart()
    {
        yield return new WaitForEndOfFrame(); // Wait one frame for everything to initialize
        
        // Add dash to UI but don't start cooldown yet
        powerUpManager.AddPermanentAbility(dashPowerUp);
    }


    // --- INPUT SYSTEM CALLBACKS ---
    public void OnMove(InputAction.CallbackContext context) {
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Run);
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context) =>
        mousePos = context.ReadValue<Vector2>();

    public void OnShoot(InputAction.CallbackContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Shoot);
        if (!canAttack) return;
        if (context.performed && projectilePrefab != null && firePoint != null)
        {
            // Get the bullet tag - you'll need to set this based on your bullet prefab's tag
            string bulletTag = "Projectile"; // Make sure this matches your pool setup

            Quaternion rot = firePoint.rotation * bulletOffset;

            // Use pool system instead of Instantiate
            GameObject bulletObj = PoolManager.Instance.SpawnFromPool(bulletTag, firePoint.position, rot);

            if (bulletObj != null)
            {
                // Get the Bullet component and set damage
                if (bulletObj.TryGetComponent<Bullet>(out var bullet))
                {
                    bullet.SetDamage(attackDamage);
                    // The bullet's OnSpawnFromPool() method will handle setting the direction
                }

                canAttack = false;
            }
            else
            {
                Debug.LogWarning("No bullets available in pool! Consider increasing pool size.");
            }
        }
    }
    
    public void OnPause(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.performed && !GameManager.Instance.isGameOver)
        {
            GameManager.Instance.TogglePause();
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.performed && !isDashing && canUseDash)
        {
            // Start the dash
            StartDash();

            // Start cooldown
            canUseDash = false;
            StartCoroutine(DashCooldown());

            // Show cooldown in UI
            if (dashPowerUp != null && powerUpManager != null)
            {
                powerUpManager.StartAbilityCooldown(dashPowerUp, dashCooldownTime);
            }
        }
    }

    private IEnumerator DashCooldown()
    {
        yield return new WaitForSeconds(dashCooldownTime);
        canUseDash = true;
    }


    private void StartDash()
    {
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Dash);
        isDashing = true;
        dashTimer = dashDuration;

        dashDirection = new Vector3(moveInput.x, 0, moveInput.y);
        if (dashDirection == Vector3.zero)
            dashDirection = transform.forward;

        dashDirection.Normalize();

        lockedRotation = playerCurrentDirection;

        // animator?.SetTrigger("Dash");
    }

    private void HandleDash()
    {
        dashTimer -= Time.deltaTime;

        controller.Move(dashDirection * dashSpeed * Time.deltaTime);

        transform.rotation = lockedRotation;

        if (dashTimer <= 0f)
            isDashing = false;
    }

    public override void OnHit()
    {
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Damage);
        base.OnHit();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetStreak();
        }

        OnInjured?.Invoke(health);
    }

    public override void OnDie()
    {
        base.OnDie();
        OnPlayerDead?.Invoke();
    }

    public override void Heal(float amount)
    {
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Heal);
        base.Heal(amount);
        
        OnInjured?.Invoke(health);
    }

    #region Collectibles Checker
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Collectible>(out Collectible collectible))
        {
            collectible.Collect(this);
        }
    }

    // Methods to modify stats for power-ups
    public void ModifySpeed(float multiplier)
    {
        speed = baseSpeed * multiplier;
    }

    public void ModifyAttackDamage(float multiplier)
    {
        attackDamage = baseAttackDamage * multiplier;
    }

    public void ModifyAttackSpeed(float multiplier)
    {
        attackSpeed = baseAttackSpeed * multiplier;
    }

    public void AddSpeedBonus(float bonus)
    {
        speed = baseSpeed + bonus;
    }

    public void AddAttackDamageBonus(float bonus)
    {
        attackDamage = baseAttackDamage + bonus;
    }

    public void AddAttackSpeedBonus(float bonus)
    {
        attackSpeed = baseAttackSpeed + bonus;
    }

    public void ResetSpeed()
    {
        speed = baseSpeed;
    }

    public void ResetAttackDamage()
    {
        attackDamage = baseAttackDamage;
    }

    public void ResetAttackSpeed()
    {
        attackSpeed = baseAttackSpeed;
    }

    public void ResetAllStats()
    {
        speed = baseSpeed;
        attackDamage = baseAttackDamage;
        attackSpeed = baseAttackSpeed;
    }

    public float GetAttackDamage() => attackDamage;
    public float GetAttackSpeed() => attackSpeed;
    public float GetSpeed() => speed;
    #endregion
}
