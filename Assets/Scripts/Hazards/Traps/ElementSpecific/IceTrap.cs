using UnityEngine;
using static ElementsScript;

public class IceTrap : HazardBase
{
    protected override Elements PlayerWeakElement => Elements.Lightning;
    protected override bool DamageOverTime => true;

    protected override void Values()
    {
        damage = 0;
        slowAmount = 0.1f;
        slowDuration = 1f;
        tractionLoss = 0.7f;
        tickRate = 0.5f;
    }
}