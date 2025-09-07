using UnityEngine;

public class AttackDamagePowerUp : PowerUp
{
    protected override void ApplyEffect(Entity entity)
    {
        if (entity is PlayerController player)
        {
            switch (PowerUpsSO.effectType)
            {
                case PowerUpsSO.EffectType.Multiplier:
                    player.ModifyAttackDamage(PowerUpsSO.effectValue);
                    break;
                case PowerUpsSO.EffectType.Percentage:
                    player.ModifyAttackDamage(1f + PowerUpsSO.effectValue / 100f);
                    break;
                case PowerUpsSO.EffectType.FlatBonus:
                    player.AddAttackDamageBonus(PowerUpsSO.effectValue);
                    break;
            }
        }
    }

    protected override void RemoveEffect(Entity entity)
    {
        if (entity is PlayerController player)
        {
            player.ResetAttackDamage();
        }
    }
}