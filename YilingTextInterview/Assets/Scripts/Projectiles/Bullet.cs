using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Bullet : Entity, IPooledObject
{
    [Header("Bullet Settings")]
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private LayerMask hitLayers = -1; 
    [SerializeField] private bool useRigidbody = true;
    
    private Vector3 moveDirection;
    private Coroutine lifeCoroutine;
    private Rigidbody rb;
    private Collider bulletCollider;

    protected override void Start()
    {
        base.Start();
        rb = GetComponent<Rigidbody>();
        bulletCollider = GetComponent<Collider>();
        
        if (bulletCollider) bulletCollider.isTrigger = true;
        
        if (rb)
        {
            rb.useGravity = false;
            rb.isKinematic = !useRigidbody;
        }
    }

    protected override void Update()
    {
        if (!useRigidbody)
        {
            base.Update();
            Move(moveDirection);
        }
    }

    void FixedUpdate()
    {
        if (useRigidbody && rb && moveDirection != Vector3.zero)
        {
            rb.linearVelocity = moveDirection * speed;
        }
    }

    public void OnSpawnFromPool()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (bulletCollider == null) bulletCollider = GetComponent<Collider>();
        
        moveDirection = transform.forward.normalized;
        
        if (rb)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false;
            rb.isKinematic = !useRigidbody;
        }
        
        if (bulletCollider) 
        {
            bulletCollider.enabled = true;
            bulletCollider.isTrigger = true;
        }
        
        canAttack = true;
        currentAttackCD = 0f;
        
        StopAllCoroutines();
        lifeCoroutine = StartCoroutine(LifetimeRoutine());
        
    }


    public void OnReturnToPool()
    {
        if (lifeCoroutine != null) 
        {
            StopCoroutine(lifeCoroutine);
            lifeCoroutine = null;
        }
        
        moveDirection = Vector3.zero;
        if (rb)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        
        if (bulletCollider) bulletCollider.enabled = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Enemy>(out Enemy enemy))
        {
            Attack(enemy);
            ReturnToPool();
            return;
        }
        
        if (other.CompareTag("Wall") || 
            other.CompareTag("Environment") || 
            other.CompareTag("Obstacles") ||
            other.CompareTag("Ground"))
        {
            ReturnToPool();
            return;
        }
        
        if (other.CompareTag("Player") || other.CompareTag(gameObject.tag))
        {
            return;
        }
    }


    private void ReturnToPool()
    {
        PoolManager.Instance.ReturnToPool(gameObject.tag, gameObject);
    }

    private System.Collections.IEnumerator LifetimeRoutine()
    {
        yield return new WaitForSeconds(lifetime);
        
        ReturnToPool();
    }

    public void SetDirection(Vector3 direction)
    {
        moveDirection = direction.normalized;
        transform.forward = moveDirection;
    }

    public void SetDamage(float damage)
    {
        UpdateDamage(damage);
    }

}