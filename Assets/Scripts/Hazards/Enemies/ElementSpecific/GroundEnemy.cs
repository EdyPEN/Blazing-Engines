using UnityEngine;

public class GroundEnemy : HazardBase
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
    }

    protected override void Attack()
    {
        Debug.Log("Ground Attacked");
    }

    protected override void DeathAction()
    {
        // base.DeathAction();
        Debug.Log("Ground Died");
    }
}
