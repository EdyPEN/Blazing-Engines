using UnityEngine;
using Unity.Netcode;
using static Player1ElementSwitch;
using System;

public class Player1Fuel : NetworkBehaviour, IDamageable
{
    [SerializeField] private NetworkVariable<float> Fuel = new NetworkVariable<float>(100);
    static NetworkVariable<bool> isDead = new NetworkVariable<bool>(false);

    [SerializeField] private float maxFuel;
    [SerializeField] private float fuelLossRate;
    [SerializeField] private float checkpointFuelGain;

    public Camera player1Camera;

    private void Start()
    {
        if (!IsHost) return;

        Fuel.Value = maxFuel;
    }

    void Update()
    {
        if (!IsHost) return;

        PassiveFuelLoss();

        if (Fuel.Value > 0) return;

        Death();

    }

    public void PassiveFuelLoss()
    {
        Fuel.Value -= fuelLossRate * Time.deltaTime;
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

    public void LoseFuel(float amount)
    {
        if (!IsHost) return;

        Fuel.Value -= amount;

        if (Fuel.Value <= 0)
            Death();
    }

    public void CheckpointFuelGain()
    {
        Fuel.Value = Mathf.Clamp(Fuel.Value + checkpointFuelGain, Fuel.Value, maxFuel);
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