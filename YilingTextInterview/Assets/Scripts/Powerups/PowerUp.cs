using UnityEngine;
using System.Collections;

public abstract class PowerUp : Collectible
{
    [SerializeField] protected PowerUpsSO PowerUpsSO;
    [SerializeField] protected bool isPersistentAbility = false;

    [SerializeField] GameObject powerUpCollectedVFX;

    protected override void TriggerEffect(Entity entity)
    {
        // Add icon to UI first
        if (entity is PlayerController player)
        {
            AddPowerUpIcon(player);
        }

        if (PowerUpsSO.duration > 0)
        {
            entity.StartCoroutine(ApplyTimedEffect(entity));

            if (powerUpCollectedVFX)
            {
                GameObject collectedVFX = Instantiate(powerUpCollectedVFX, entity.gameObject.transform.position, powerUpCollectedVFX.transform.rotation);
                collectedVFX.transform.SetParent(entity.gameObject.transform, false);
                collectedVFX.transform.localPosition = Vector3.zero;
                Destroy(collectedVFX, PowerUpsSO.duration);
            }

        }
        else
        {
            ApplyInstantEffect(entity);
            if (!isPersistentAbility)
            {
                DestroyThis();
            }
            
            if (powerUpCollectedVFX)
            {
                GameObject collectedVFX = Instantiate(powerUpCollectedVFX, entity.gameObject.transform.position, powerUpCollectedVFX.transform.rotation);
                collectedVFX.transform.SetParent(entity.gameObject.transform, false);
                collectedVFX.transform.localPosition = Vector3.zero;
                Destroy(collectedVFX, 1f);
            }
        }
    }
    
    protected virtual IEnumerator ApplyTimedEffect(Entity entity)
    {
        ApplyEffect(entity);
        yield return new WaitForSeconds(PowerUpsSO.duration);
        RemoveEffect(entity);
        
        if (!isPersistentAbility)
        {
            DestroyThis();
        }
    }
    
    protected virtual void ApplyInstantEffect(Entity entity)
    {
        ApplyEffect(entity);
    }
    
    protected abstract void ApplyEffect(Entity entity);
    protected virtual void RemoveEffect(Entity entity) { }
    
    public virtual bool TryUseAbility(Entity entity)
    {
        if (!isPersistentAbility) return false;
        
        TriggerEffect(entity);
        return true;
    }
    
    protected virtual void AddPowerUpIcon(PlayerController player)
    {
        PowerUpManager powerUpManager = FindFirstObjectByType<PowerUpManager>();
        
        if (powerUpManager == null)
        {
            Debug.LogError("PowerUp: PowerUpManager not found in scene!");
            return;
        }
        
        if (isPersistentAbility)
        {
            powerUpManager.AddPermanentAbility(PowerUpsSO);
        }
        else
        {
            powerUpManager.AddPowerUp(PowerUpsSO);
        }
        
        Debug.Log($"PowerUp: Added {PowerUpsSO.powerUpName} to PowerUpManager");
    }
}