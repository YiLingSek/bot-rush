public class SpeedBoostPowerUp : PowerUp
{
    protected override void ApplyEffect(Entity entity)
    {
        if (entity is PlayerController player)
        {
            switch (PowerUpsSO.effectType)
            {
                case PowerUpsSO.EffectType.Multiplier:
                    player.ModifySpeed(PowerUpsSO.effectValue);
                    break;
                case PowerUpsSO.EffectType.Percentage:
                    player.ModifySpeed(1f + PowerUpsSO.effectValue / 100f);
                    break;
                case PowerUpsSO.EffectType.FlatBonus:
                    player.AddSpeedBonus(PowerUpsSO.effectValue);
                    break;
            }
        }
    }

    protected override void RemoveEffect(Entity entity)
    {
        if (entity is PlayerController player)
        {
            player.ResetSpeed();
        }
    }
}