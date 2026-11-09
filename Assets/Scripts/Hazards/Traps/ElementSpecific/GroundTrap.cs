using UnityEngine;
using static ElementsScript;

public class GroundTrap : HazardBase
{
    protected override Elements PlayerWeakElement => Elements.Fire;
    protected override bool DamageOverTime => true;

    protected override void Values()
    {
        damage = 5;
        slowAmount = 0f;
        slowDuration = 0f;
        tickRate = 1f;
    }
}