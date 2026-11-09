using UnityEngine;
using UnityEngine.InputSystem;

public class FireEnemy : HazardBase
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
        base.Attack();
    }

    protected override void DeathAction()
    {
        // base.DeathAction();
        Debug.Log("Fire Died");
    }
}
