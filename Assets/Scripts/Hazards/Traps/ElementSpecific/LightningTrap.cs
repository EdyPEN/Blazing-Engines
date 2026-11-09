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
        specialDuration = 4f;
    }

    protected override void ApplySpecialEffects(Player1Movement player)
    {
        player.Paralyze(specialDuration);
    }
}