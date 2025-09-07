using UnityEngine;

[CreateAssetMenu(fileName = "PowerUp", menuName = "ScriptableObjects/PowerUp")]
public class PowerUpsSO : ScriptableObject
{
    [Header("Basic Info")]
    public string powerUpName;
    public Sprite iconSprite;
    public Color iconTint = Color.white;
    
    [Header("Effect Configuration")]
    public float duration;
    public float effectValue;
    
    [Header("Effect Type")]
    [Tooltip("How to interpret the effectValue")]
    public EffectType effectType = EffectType.Multiplier;
    
    public enum EffectType
    {
        Multiplier,     // 1.5f = 50% increase
        Percentage,     // 50f = 50% increase  
        FlatBonus,      // 10f = +10 to stat
        Absolute        // 100f = set stat to 100
    }
}