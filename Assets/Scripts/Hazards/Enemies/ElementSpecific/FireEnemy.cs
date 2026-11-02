using UnityEngine;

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
        Debug.Log("Fire Attacked");
    }

    protected override void DeathAction()
    {
        // base.DeathAction();
        Debug.Log("Fire Died");
    }
}
