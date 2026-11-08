using UnityEngine;
using static ElementsScript;

public class GroundTrap : HazardBase
{
    protected override Elements PlayerWeakElement => Elements.Fire;
    protected override bool DamageOverTime => true;

    //void Values()
    //{
    //    damage = ;
    //    slowAmount = ;
    //    slowDuration = ;
    //}
}