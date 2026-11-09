using UnityEngine;
using Unity.Netcode;
using static Player1ElementSwitch;
using System;

public class Player1Health : NetworkBehaviour, IDamageable
{
    [SerializeField] private NetworkVariable<float> Fuel = new NetworkVariable<float>(100);

    public Camera player1Camera;

    void Start()
    {

    }

    void Update()
    {
        if (!IsHost) return;

        Console.WriteLine(Fuel);

        if (Fuel.Value > 0) return;

        Death();

    }

    public void TakeHazardDamage(HazardData hazardData)
    {
        if (hazardData.elementName == player1ElementWeakness)
        {
            Fuel.Value -= (hazardData.damage * 2);
            return;
        }
        else if (hazardData.elementName == player1ElementResistance)
            Fuel.Value -= (hazardData.damage / 2);
        else
            Fuel.Value -= hazardData.damage;

        if (Fuel.Value <= 0)
            Death();
    }
    public void TakeDamage(BulletData bulletData)
    {
        if (bulletData.elementName == player1ElementWeakness)
        {
            Fuel.Value -= (bulletData.damage * 2);
            return;
        }
        else if (bulletData.elementName == player1ElementResistance)
            Fuel.Value -= (bulletData.damage / 2);
        else
            Fuel.Value -= bulletData.damage;

        if (Fuel.Value <= 0)
            Death();
    }

    public void Death()
    {
        if (!IsHost) return;

        this.GetComponentInChildren<MeshRenderer>().enabled = false;
        this.GetComponent<Player1Movement>().enabled = false;
        player1Camera.GetComponent<Player1CameraMovement>().enabled = false;

        //PlayerDed
    }
}