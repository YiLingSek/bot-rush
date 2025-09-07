using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class MeleeEnemy : Enemy
{
    void Reset()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        if (col) col.isTrigger = true;
    }

    void OnTriggerStay(Collider other)
    {  
        if (other.TryGetComponent<PlayerController>(out PlayerController playerController))
        {
            if (playerController != null && canAttack)
            {
                Attack(playerController);
            }
        }
    }

    public override void OnSpawnFromPool()
    {
        Debug.Log($"🥊 MeleeEnemy OnSpawnFromPool START - Parent: {(transform.parent ? transform.parent.name : "NULL")}");
        
        base.OnSpawnFromPool();
        
        Debug.Log($"🥊 MeleeEnemy OnSpawnFromPool END - Parent: {(transform.parent ? transform.parent.name : "NULL")}");
        
        // Any melee-specific spawn logic
        // DO NOT change parent here!
    }

    public override void OnReturnToPool()
    {
        base.OnReturnToPool();
        // Any melee-specific cleanup
    }
}
