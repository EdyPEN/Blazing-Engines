using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class IceEnemy : HazardBase
{
    public List<GameObject> IceEnemies;
    public bool isBoss;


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

    protected override void DeathAction()
    {
        base.DeathAction();
        Debug.Log("Ice Died");
    }
}
