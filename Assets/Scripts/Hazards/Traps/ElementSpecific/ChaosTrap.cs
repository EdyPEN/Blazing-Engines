using UnityEngine;
using static ElementsScript;

public class ChaosTrap : HazardBase
{
    protected override Elements PlayerWeakElement => Elements.Ground;

    protected override void Values()
    {
        damage = 5;
        slowAmount = 0f;
        slowDuration = 0f;
        specialDuration = 3f;
    }

    protected override void ApplySpecialEffects(Player1Movement player, float strength)
    {
        player.InvertControls(specialDuration * strength);
    }
}