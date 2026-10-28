using System;
using UnityEngine;

public class LightningEnemy : HazardBase
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    protected override void DeathAction()
    {
        // base.DeathAction();
        Debug.Log("Fire Died");
    }
}
