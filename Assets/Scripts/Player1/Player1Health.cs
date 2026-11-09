using UnityEngine;
using Unity.Netcode;
using static Player1ElementSwitch;
using System;

public class Player1Health : NetworkBehaviour, IDamageable
{
    [SerializeField] private NetworkVariable<float> Fuel = new NetworkVariable<float>(100);
    private NetworkVariable<bool> isDead = new NetworkVariable<bool>(false);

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
        if (!IsHost || isDead.Value) return;

        isDead.Value = true;
        ApplyDeathVisual(true);

        GetComponent<Player1Movement>().enabled = false;
        player1Camera.GetComponent<Player1CameraMovement>().enabled = false;
    }

    public float CurrentFuel => Fuel.Value;
    public event Action<float> FuelChanged;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        Fuel.OnValueChanged += OnFuelChanged;
        isDead.OnValueChanged += OnDeathChanged;

        FuelChanged?.Invoke(Fuel.Value);
        ApplyDeathVisual(isDead.Value);
    }

    public override void OnNetworkDespawn()
    {
        Fuel.OnValueChanged -= OnFuelChanged;
        isDead.OnValueChanged -= OnDeathChanged;
        base.OnNetworkDespawn();
    }

    void OnFuelChanged(float previousValue, float newValue)
    {
        FuelChanged?.Invoke(newValue);
    }

    void OnDeathChanged(bool previousValue, bool newValue)
    {
        ApplyDeathVisual(newValue);
    }

    void ApplyDeathVisual(bool dead)
    {
        MeshRenderer meshRenderer = GetComponentInChildren<MeshRenderer>();
        if (meshRenderer != null)
            meshRenderer.enabled = !dead;
    }
}