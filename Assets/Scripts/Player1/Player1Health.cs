using UnityEngine;
using Unity.Netcode;
using static Player1ElementSwitch;

public class Player1Health : NetworkBehaviour
{
    private NetworkVariable<float> Fuel = new NetworkVariable<float>(100);

    void Start()
    {

    }

    void Update()
    {
        if (!IsHost) return;

        if (Fuel.Value > 0) return;

        Death();

    }

    public void TakeDamage(float amount)
    {
        if (!IsServer) return;

        Fuel.Value -= amount;

        if (Fuel.Value <= 0)
            Death();
    }

    public void TakeDamage(HazardData hazardData)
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

    public void Death()
    {
        //PlayerDed
    }
}