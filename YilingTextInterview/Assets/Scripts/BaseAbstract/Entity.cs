using UnityEngine;

public class Entity : MonoBehaviour
{
    [Header("Entity Attribute")]
    [SerializeField] protected bool isImmuneToDamage;
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float health = 100f;
    [SerializeField] public float speed = 5f;
    [SerializeField] protected float attackDamage = 10f;
    [SerializeField] protected float attackSpeed = 0.5f;

    [Header("Damaged Indicator")]
    [SerializeField] FloatingDamageTextItem damageTextItem;

    [Header("Internal Attributes and Calculation")]
    protected bool canAttack = true;
    protected float currentAttackCD = 0f;

    protected virtual void Start()
    {
        health = maxHealth;
    }

    public virtual void Move(Vector3 direction)
    {
        if (direction.sqrMagnitude > 1f)
            direction.Normalize();

        transform.position += direction * speed * Time.deltaTime;
    }

    public virtual void Heal(float healVal)
    {
        health = Mathf.Min(health + healVal, maxHealth);
    }

    public virtual void Attack(Entity target)
    {
        if (target == null) return;
        if (!canAttack) return;

        Debug.Log("Trigger Attack on : " + gameObject.name + " to target: " + target.gameObject.name);

        target.Damage(attackDamage);
        canAttack = false;
    }

    public virtual void ResetHealth()
    {
        health = maxHealth;
    }

    #region Internal
    protected void Damage(float damage)
    {
        if (isImmuneToDamage) return;

        Debug.Log("Im took damaged! : " + gameObject.name);
        health -= damage;
        OnHit();
        SpawnDamageFeedbacks(damage);

        if (health <= 0)
        {
            Die();
        }
    }

    protected void Die()
    {
        OnDie();
        
        // Don't destroy if this is a pooled object
        if (this is IPooledObject)
        {
            return; // OnDie() will handle pool return
        }
        
        Destroy(this.gameObject);
    }

    protected virtual void Update()
    {
        HandleAttackCooldown();
    }

    private void HandleAttackCooldown()
    {
        if (canAttack) return;

        currentAttackCD += Time.deltaTime;
        if (currentAttackCD >= 1f / attackSpeed)
        {
            canAttack = true;
            currentAttackCD = 0f;
        }
    }

    public virtual void ResetAttackCooldown()
    {
        canAttack = true;
        currentAttackCD = 0f;
    }
    #endregion

    #region Getters and Setters
    public float GetHealth() => health;
    public float GetMaxHealth() => maxHealth;
    public void UpdateDamage(float newDamage) => attackDamage = newDamage;
    #endregion

    #region Actions and Events
    public virtual void OnDie() { }
    public virtual void OnHit() { }
    protected virtual void SpawnDamageFeedbacks(float damage) 
    {
        if (damageTextItem != null)
        {
            FloatingDamageTextItem damagedUI = Instantiate(damageTextItem, transform.position + new Vector3(0,2,0), Quaternion.identity);
            damagedUI.Setup(damage);
        }
    }
    #endregion
}