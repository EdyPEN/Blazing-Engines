using UnityEngine;
using static ElementsScript;

public class FireTrap : HazardBase
{
    protected override Elements PlayerWeakElement => Elements.Ice;

    protected override void Values()
    {
        damage = 30;
        slowAmount = 0.2f;
        slowDuration = 1.5f;
    }
}