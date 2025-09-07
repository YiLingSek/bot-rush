using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Enemy : Entity, IPooledObject
{
    protected PlayerController player => PlayerController.Instance;
    private BoxCollider col; 

    [SerializeField] GameObject onDieParticlePrefab;
    [SerializeField] private string deathParticlePoolTag = "DeathParticle";
    
    [Header("Score Settings")]
    [SerializeField] private int scoreValue = 100;
    [SerializeField] private int streakThresholdForBonus = 5;
    [SerializeField] private float maxStreakMultiplier = 3f;

    [Header("Power-Up Drop Settings")]
    [SerializeField] private bool canDropPowerUps = true;
    [SerializeField] private float powerUpDropChance = 0.15f; 
    [SerializeField] private PowerUpDropData[] possibleDrops;
    public static event System.Action<Enemy> OnAnyEnemyDied;

    [System.Serializable]
    public class PowerUpDropData
    {
        public GameObject powerUpPrefab;
        public float dropWeight = 1f; 
        [Tooltip("Additional chance modifier for this specific power-up")]
        public float individualChance = 1f;
    }

    void Awake()
    {
        col = GetComponent<BoxCollider>();
    }

    void Reset()
    {
        col = GetComponent<BoxCollider>();
        if (col) col.isTrigger = true;
    }

    public bool HasPlayer() => player != null;

    public Vector3 GetPlayerPosition()
    {
        if (player == null) return Vector3.zero;
        return player.transform.position;
    }

    public override void OnDie()
    {
        if (GameManager.Instance != null)
        {
            OnAnyEnemyDied?.Invoke(this);
            int comboMultiplier = GameManager.Instance.CurrentStreak + 1;
            int finalScore = scoreValue * comboMultiplier;
            
            GameManager.Instance.AddToScore(finalScore);
            GameManager.Instance.IncrementStreak();
            
            if (comboMultiplier > 1)
            {
                Debug.Log($"Combo x{comboMultiplier}! Base: {scoreValue}, Total: {finalScore}");
            }
        }

        TrySpawnPowerUp();

        if (onDieParticlePrefab)
        {
            GameObject deathvfx = Instantiate(onDieParticlePrefab, transform.position, onDieParticlePrefab.transform.rotation);
            //No need to pool VFX as their lifespan are just too short for the hastle
            //PoolManager.Instance.SpawnFromPool(deathParticlePoolTag, transform.position, Quaternion.identity);
        }

        PoolManager.Instance.ReturnToPool(gameObject.tag, this.gameObject);
    }

    private void TrySpawnDeathVFX()
    {
        if (onDieParticlePrefab)
        {
            
        }
    }

    private void TrySpawnPowerUp()
    {
        if (!canDropPowerUps || possibleDrops == null || possibleDrops.Length == 0)
            return;

        if (Random.value > powerUpDropChance)
            return;

        GameObject selectedPowerUp = SelectWeightedPowerUp();
        
        if (selectedPowerUp != null)
        {
            Vector3 spawnPosition = transform.position + Vector3.up * 0.5f;
            Instantiate(selectedPowerUp, spawnPosition, Quaternion.identity);
            
            Debug.Log($"Enemy dropped: {selectedPowerUp.name}");
        }
    }

    private GameObject SelectWeightedPowerUp()
    {
        if (possibleDrops.Length == 1)
        {
            return Random.value <= possibleDrops[0].individualChance ? possibleDrops[0].powerUpPrefab : null;
        }

        float totalWeight = 0f;
        foreach (var drop in possibleDrops)
        {
            if (Random.value <= drop.individualChance)
            {
                totalWeight += drop.dropWeight;
            }
        }

        if (totalWeight <= 0f)
            return null;

        float randomWeight = Random.value * totalWeight;
        float currentWeight = 0f;

        foreach (var drop in possibleDrops)
        {
            if (Random.value <= drop.individualChance)
            {
                currentWeight += drop.dropWeight;
                if (randomWeight <= currentWeight)
                {
                    return drop.powerUpPrefab;
                }
            }
        }

        return null;
    }

    // ---- Pool lifecycle ----
    public virtual void OnSpawnFromPool()
    {
        Debug.Log($"{name} spawning from pool...");
        
        ResetHealth();
        ResetAttackCooldown();
        
        if (col) col.enabled = true;
        
        isImmuneToDamage = false;
        
        Debug.Log($"{name} spawned successfully - Health: {GetHealth()}/{GetMaxHealth()}");
    }

    public virtual void OnReturnToPool()
    {
        Debug.Log($"{name} returning to pool...");
        
        if (col) col.enabled = false;
        
        isImmuneToDamage = true;
        
        Debug.Log($"{name} returned to pool successfully");
    }
}