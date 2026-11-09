using UnityEngine;
using static ElementsScript;

public class LightningTrap : HazardBase
{
    protected override Elements PlayerWeakElement => Elements.Chaos;

    protected override void Values()
    {
        damage = 5;
        slowAmount = 0f;
        slowDuration = 0f;
        specialDuration = 1.5f;
    }

    protected override void ApplySpecialEffects(Player1Movement player, float strength)
    {
        player.Paralyze(specialDuration * strength);
    }
}