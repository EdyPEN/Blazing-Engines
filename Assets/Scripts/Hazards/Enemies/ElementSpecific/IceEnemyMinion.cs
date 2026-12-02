using UnityEngine;

public class IceEnemyMinion : HazardBase
{
    public IceEnemy IceBoss;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    new void Update()
    {
        base.Update();
        //transform.RotateAround()
    }

    protected override void Attack()
    {
        base.Attack();
    }

    protected override void TrackPlayer() { }

    public override void DeathAction()
    {
        if (IceBoss != null)
        {
            IceBoss.DeathAction();
        }

        base.DeathAction();
        Debug.Log("Mini Ice Died");
    }
}
