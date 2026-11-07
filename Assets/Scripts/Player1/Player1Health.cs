using UnityEngine;
using Unity.Netcode;
using System;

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
}
