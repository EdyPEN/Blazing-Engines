using UnityEngine;

public class ChaosEnemy : HazardBase
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
        Debug.Log("Chaos Update");
    }

    protected override void Attack()
    {
        Debug.Log("Chaos Attacked");
    }

    protected override void DeathAction()
    {
        // base.DeathAction();
        Debug.Log("Chaos Died");
    }
}
