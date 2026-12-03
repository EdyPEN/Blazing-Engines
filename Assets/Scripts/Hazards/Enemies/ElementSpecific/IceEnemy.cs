using UnityEngine;

public class IceEnemy : HazardBase
{
    public EnemyParent enemyParent;

    // Update is called once per frame
    new void Update()
    {
        base.Update();
    }

    protected override void Attack()
    {
        base.Attack();
    }

    public override void DeathAction(bool killedByWeakness)
    {
        base.DeathAction(killedByWeakness);

        if (killedByWeakness)
            enemyParent.KillChildren();
    }
}
