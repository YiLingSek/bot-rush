using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider))]
public class Poison : Entity, IPooledObject
{
    [Header("Poison Settings")]
    [SerializeField] private float lifetime = 3f;
    
    private BoxCollider col;
    private Coroutine lifetimeCoroutine;
    private Coroutine damageCoroutine;
    private PlayerController currentPlayer;

    protected override void Start()
    {
        base.Start();
        col = GetComponent<BoxCollider>();
        if (col) col.isTrigger = true;
    }

    void Reset()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        if (col) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"☠️ Poison trigger entered by: {other.name}");
        
        if (other.TryGetComponent<PlayerController>(out PlayerController player))
        {
            Debug.Log($"☠️ Player entered poison area: {name}");
            currentPlayer = player;
            // Start continuous damage
            if (damageCoroutine == null)
            {
                damageCoroutine = StartCoroutine(ContinuousDamage());
                Debug.Log($"☠️ Started continuous damage for {name}");
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out PlayerController player) && player == currentPlayer)
        {
            Debug.Log($"☠️ Player exited poison area: {name}");
            currentPlayer = null;
            // Stop continuous damage
            if (damageCoroutine != null)
            {
                StopCoroutine(damageCoroutine);
                damageCoroutine = null;
                Debug.Log($"☠️ Stopped continuous damage for {name}");
            }
        }
    }

    private System.Collections.IEnumerator ContinuousDamage()
    {
        Debug.Log($"☠️ Continuous damage started for {name}");
        while (currentPlayer != null && gameObject.activeInHierarchy)
        {
            Debug.Log($"☠️ Poison dealing {attackDamage} damage to player");
            Attack(currentPlayer);
            yield return new WaitUntil(() => { return canAttack; });
        }
        Debug.Log($"☠️ Continuous damage ended for {name}");
        damageCoroutine = null;
    }

    // Pool interface methods
    public void OnSpawnFromPool()
    {
        Debug.Log($"☠️ === POISON SPAWN DEBUG ===");
        Debug.Log($"☠️ Poison {name} spawned from pool");
        Debug.Log($"☠️ GameObject active: {gameObject.activeInHierarchy}");
        Debug.Log($"☠️ Transform position: {transform.position}");
        Debug.Log($"☠️ Transform parent: {(transform.parent ? transform.parent.name : "None")}");
        
        // Ensure components are ready
        if (col == null) col = GetComponent<BoxCollider>();
        
        // Reset health and attack states
        ResetHealth();
        ResetAttackCooldown();
        
        // Enable collider
        if (col) 
        {
            col.enabled = true;
            col.isTrigger = true;
            Debug.Log($"☠️ Collider enabled: {col.enabled}, isTrigger: {col.isTrigger}");
        }
        else
        {
            Debug.LogError($"☠️ No BoxCollider found on {name}!");
        }
        
        // Reset player reference
        currentPlayer = null;
        
        // Start lifetime countdown
        if (lifetimeCoroutine != null) StopCoroutine(lifetimeCoroutine);
        lifetimeCoroutine = StartCoroutine(LifetimeRoutine());
        
        // Force GameObject to be active if it isn't
        if (!gameObject.activeInHierarchy)
        {
            Debug.LogWarning($"☠️ Poison {name} was not active, forcing activation!");
            gameObject.SetActive(true);
        }
        
        Debug.Log($"☠️ Poison spawn complete - Damage: {attackDamage}, Lifetime: {lifetime}");
        Debug.Log($"☠️ === END POISON SPAWN DEBUG ===");
    }

    public void OnReturnToPool()
    {
        Debug.Log($"☠️ Poison {name} returning to pool");
        
        // Stop all coroutines
        if (lifetimeCoroutine != null)
        {
            StopCoroutine(lifetimeCoroutine);
            lifetimeCoroutine = null;
        }
        
        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }
        
        // Clear player reference
        currentPlayer = null;
        
        // Disable collider
        if (col) col.enabled = false;
        
        Debug.Log($"☠️ Poison {name} returned to pool");
    }

    private System.Collections.IEnumerator LifetimeRoutine()
    {
        Debug.Log($"☠️ Poison {name} lifetime started: {lifetime} seconds");
        yield return new WaitForSeconds(lifetime);
        
        Debug.Log($"☠️ Poison {name} lifetime expired");
        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (PoolManager.Instance != null)
        {
            PoolManager.Instance.ReturnToPool(gameObject.tag, gameObject);
        }
        else
        {
            Debug.LogError($"☠️ PoolManager.Instance is null! Cannot return {name} to pool");
        }
    }
    
    // Add this method to force visibility for debugging
    void OnDrawGizmos()
    {
        // Draw poison area in editor
        Gizmos.color = Color.green;
        if (col != null)
        {
            Gizmos.DrawWireCube(transform.position + col.center, col.size);
        }
        else
        {
            Gizmos.DrawWireCube(transform.position, Vector3.one);
        }
    }
}