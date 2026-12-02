using UnityEngine;

public class LightningEnemy : HazardBase
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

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
        Debug.Log("Lightning Died");
    }
}
