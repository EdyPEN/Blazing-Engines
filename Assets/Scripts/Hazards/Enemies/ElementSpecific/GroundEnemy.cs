using Unity.Netcode;
using UnityEngine;

public class GroundEnemy : HazardBase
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
        Invoke(nameof(DestroyAfterDelay), 10);
    }

    private void DestroyAfterDelay()
    {
        gameObject.GetComponent<NetworkObject>().Despawn();
    }

    public override void DeathAction(bool killedByWeakness)
    {
        base.DeathAction(killedByWeakness);
        Debug.Log("Ground Died");
    }
}
