using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(BoxCollider))]
public class RangeEnemy : Enemy
{
    [Header("Range Enemy Settings")]
    [SerializeField] private string projectilePoolTag = "EnemyBullet";
    [SerializeField] NavMeshAgent m_Agent;
    [SerializeField] Animator animator;
    
    private Vector3 originalPosition;
    private bool navMeshReady = false;
    private bool isInitializing = false;

    protected override void Start()
    {
        base.Start();
        originalPosition = transform.position;
        
        // Initialize NavMeshAgent safely
        InitializeNavMeshAgent();
    }

    private void InitializeNavMeshAgent()
    {
        if (m_Agent == null || isInitializing) return;
        
        isInitializing = true;
        
        try
        {
            // Ensure agent is enabled
            if (!m_Agent.enabled)
            {
                m_Agent.enabled = true;
            }
            
            // Check if we're on the NavMesh
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                // If we're not close enough to the NavMesh, warp to it
                if (Vector3.Distance(transform.position, hit.position) > 0.1f)
                {
                    Debug.Log($"🏹 Warping {name} to NavMesh from {transform.position} to {hit.position}");
                    m_Agent.Warp(hit.position);
                }
                
                navMeshReady = true;
                Debug.Log($"🏹 {name} NavMesh initialized successfully");
            }
            else
            {
                Debug.LogWarning($"🏹 {name}: Not on NavMesh! Position: {transform.position}");
                navMeshReady = false;
                
                // Try to find the nearest NavMesh point with a larger search radius
                if (NavMesh.SamplePosition(transform.position, out NavMeshHit farHit, 10f, NavMesh.AllAreas))
                {
                    Debug.Log($"🏹 Found distant NavMesh point for {name}, warping to {farHit.position}");
                    m_Agent.Warp(farHit.position);
                    navMeshReady = true;
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"🏹 NavMeshAgent initialization error in {name}: {e.Message}");
            navMeshReady = false;
        }
        finally
        {
            isInitializing = false;
        }
    }

    protected override void Update()
    {
        base.Update();

        if (!HasPlayer() || !navMeshReady || !m_Agent || !m_Agent.enabled || !m_Agent.isOnNavMesh) return;

        try
        {
            Vector3 playerPos = GetPlayerPosition();
            
            // Additional safety check
            if (!m_Agent.isActiveAndEnabled || m_Agent.pathPending)
            {
                return;
            }
            
            // Move towards player
            m_Agent.SetDestination(playerPos);

            // Check if within stopping distance
            float distanceToPlayer = Vector3.Distance(transform.position, playerPos);
            bool withinStoppingDistance = distanceToPlayer <= m_Agent.stoppingDistance;

            if (animator)
                animator.SetBool("Channelling", withinStoppingDistance && canAttack);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"🏹 NavMeshAgent error in {name}: {e.Message}");
            navMeshReady = false;
            
            // Try to reinitialize
            StartCoroutine(DelayedReinitialize());
        }
    }

    private System.Collections.IEnumerator DelayedReinitialize()
    {
        yield return new WaitForSeconds(1f);
        
        // Move try-catch outside of yield
        try
        {
            InitializeNavMeshAgent();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"🏹 Error in delayed reinitialize for {name}: {e.Message}");
        }
    }

    public void CastRangeAttack()
    {
        if (!canAttack || !HasPlayer()) return;

        canAttack = false;
        
        Vector3 playerPosition = GetPlayerPosition();
        Vector3 direction = (playerPosition - transform.position).normalized;
        
        // Make the enemy face the direction of the attack
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = targetRotation;
            
            // Alternative: If you want smooth rotation instead of instant
            // transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }
        
        // Spawn poison at player's position
        Vector3 spawnPosition = playerPosition;
        Quaternion rotation = Quaternion.LookRotation(direction);
        
        Debug.Log($"🏹 RangeEnemy {name} casting attack at position: {spawnPosition}");
        
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Poison);
        GameObject projectile = PoolManager.Instance.SpawnFromPool(
            projectilePoolTag, 
            spawnPosition,
            rotation
        );
        
        if (projectile != null)
        {
            Debug.Log($"🏹 Spawned projectile: {projectile.name} at {projectile.transform.position}");
            
            // Move to scene root
            projectile.transform.SetParent(null);
            
            if (projectile.TryGetComponent<Entity>(out var projectileEntity))
            {
                projectileEntity.UpdateDamage(attackDamage);
            }
        }
        else
        {
            Debug.LogError($"🏹 Failed to spawn projectile from pool: {projectilePoolTag}");
        }
    }
    public override void OnSpawnFromPool()
    {
        Debug.Log($"🏹 RangeEnemy {name} spawning from pool...");
        
        base.OnSpawnFromPool();
        
        // Reset NavMeshAgent more carefully
        navMeshReady = false;
        
        if (m_Agent)
        {
            // Stop the agent first
            if (m_Agent.enabled && m_Agent.isOnNavMesh)
            {
                m_Agent.isStopped = true;
                m_Agent.ResetPath();
            }
            
            // Disable temporarily
            m_Agent.enabled = false;
            
            // Re-enable and reinitialize after a delay
            StartCoroutine(ResetNavMeshAgentCoroutine());
        }
        
        // Reset animator
        if (animator)
        {
            animator.SetBool("Channelling", false);
        }
    }

    
    private System.Collections.IEnumerator ResetNavMeshAgentCoroutine()
    {
        // Wait a few frames for the object to be properly positioned
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        
        if (m_Agent && gameObject.activeInHierarchy)
        {
            // Move try-catch outside of yield statements
            bool success = false;
            
            // Re-enable NavMeshAgent
            try
            {
                m_Agent.enabled = true;
                success = true;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"🏹 Error enabling NavMeshAgent for {name}: {e.Message}");
                success = false;
            }
            
            if (success)
            {
                // Wait one more frame
                yield return null;
                
                // Initialize NavMesh
                try
                {
                    InitializeNavMeshAgent();
                    
                    if (navMeshReady)
                    {
                        m_Agent.isStopped = false;
                        Debug.Log($"🏹 RangeEnemy {name} NavMeshAgent reset successfully");
                    }
                    else
                    {
                        Debug.LogWarning($"🏹 RangeEnemy {name} NavMeshAgent failed to initialize");
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"🏹 Error initializing NavMeshAgent for {name}: {e.Message}");
                }
            }
        }
    }


    public override void OnReturnToPool()
    {
        Debug.Log($"🏹 RangeEnemy {name} returning to pool...");
        
        // Stop all coroutines
        StopAllCoroutines();
        
        // Safely disable NavMeshAgent
        if (m_Agent && m_Agent.enabled)
        {
            try
            {
                if (m_Agent.isOnNavMesh)
                {
                    m_Agent.isStopped = true;
                    m_Agent.ResetPath();
                }
                m_Agent.enabled = false;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"🏹 Error disabling NavMeshAgent for {name}: {e.Message}");
            }
        }
        
        // Reset animator
        if (animator)
        {
            animator.SetBool("Channelling", false);
        }
        
        navMeshReady = false;
        
        base.OnReturnToPool();
    }

    // Add this method to check NavMesh status in editor
    void OnDrawGizmosSelected()
    {
        if (m_Agent != null && navMeshReady)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, m_Agent.stoppingDistance);
            
            if (m_Agent.hasPath)
            {
                Gizmos.color = Color.red;
                Vector3[] corners = m_Agent.path.corners;
                for (int i = 0; i < corners.Length - 1; i++)
                {
                    Gizmos.DrawLine(corners[i], corners[i + 1]);
                }
            }
        }
    }
}