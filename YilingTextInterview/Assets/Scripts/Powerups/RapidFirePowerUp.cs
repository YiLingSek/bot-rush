using UnityEngine;

public class RapidFirePowerUp : PowerUp
{
    protected override void ApplyEffect(Entity entity)
    {
        if (entity is PlayerController player)
        {
            switch (PowerUpsSO.effectType)
            {
                case PowerUpsSO.EffectType.Multiplier:
                    player.ModifyAttackSpeed(PowerUpsSO.effectValue);
                    break;
                case PowerUpsSO.EffectType.Percentage:
                    player.ModifyAttackSpeed(1f + PowerUpsSO.effectValue / 100f);
                    break;
                case PowerUpsSO.EffectType.FlatBonus:
                    player.AddAttackSpeedBonus(PowerUpsSO.effectValue);
                    break;
            }
        }
    }

    protected override void RemoveEffect(Entity entity)
    {
        if (entity is PlayerController player)
        {
            player.ResetAttackSpeed();
        }
    }
}
