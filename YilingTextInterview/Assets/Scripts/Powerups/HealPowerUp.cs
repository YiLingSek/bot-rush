using UnityEngine;

public class HealPowerUp : PowerUp
{
    protected override void ApplyEffect(Entity entity)
    {
        if (entity is PlayerController player)
        {
            player.Heal(PowerUpsSO.effectValue);
        }
    }
}