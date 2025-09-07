using UnityEngine;
public abstract class Collectible : MonoBehaviour
{
    [SerializeField] protected GameObject visuals;
    public bool isValid = true;
    
    public virtual void Collect(Entity target)
    {
        if (!isValid) return;
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Collect);
        Debug.Log($"Collectible: {gameObject.name} collected by {target.name}");
        
        DisableCollectible();
        TriggerEffect(target);
    }
    
    protected abstract void TriggerEffect(Entity entity);
    
    protected virtual void DisableCollectible()
    {
        isValid = false;
        if (visuals) visuals.SetActive(false);
    }
    
    protected void DestroyThis()
    {
        Destroy(gameObject);
    }
}