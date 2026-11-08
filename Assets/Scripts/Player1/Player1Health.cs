using UnityEngine;
using Unity.Netcode;
using System;
using static Player1ElementSwitch;

public class Player1Health : NetworkBehaviour
{
    private NetworkVariable<float> Fuel = new NetworkVariable<float>(100);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Fuel.Value > 0) return;

        if (IsHost)
        {
            Console.WriteLine("Game Over");
        }

        else
        {
            Console.WriteLine("You win");
        }

    }
    public void TakeDamage(HazardData hazardData)
    {
        if (hazardData.elementName == data.elementWeakness)
        {
            DeathAction();
            return;
        }
        else
            currentHealth -= hazardData.damage;

        if (currentHealth <= 0)
            DeathAction();
    }
}
