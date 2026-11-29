using UnityEngine;
using Unity.Netcode;
using static Player1ElementSwitch;
using System;

public class Player1Fuel : NetworkBehaviour, IDamageable
{
    [SerializeField] private NetworkVariable<float> Fuel = new NetworkVariable<float>(100);
    public static NetworkVariable<bool> isDead = new NetworkVariable<bool>(false);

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

        if (Fuel.Value > 0)
            PassiveFuelLoss();
        else
            Death();
    }

    public void PassiveFuelLoss()
    {
        Fuel.Value -= fuelLossRate * Time.deltaTime;
    }

    public void TakeHazardDamage(HazardData hazardData)
    {
        if (Fuel.Value > 0)
        {
            if (hazardData.elementName == player1ElementWeakness)
            {
                Fuel.Value -= Mathf.Clamp((hazardData.damage * 2), 0, Fuel.Value);
                return;
            }
            else if (hazardData.elementName == player1ElementResistance)
                Fuel.Value -= Mathf.Clamp((hazardData.damage / 2), 0, Fuel.Value);
            else
                Fuel.Value -= Mathf.Clamp(hazardData.damage, 0, Fuel.Value);
        }
    }

    public void TakeDamage(BulletData bulletData)
    {
        if (Fuel.Value > 0)
        {
            if (bulletData.elementName == player1ElementWeakness)
            {
                Fuel.Value -= Mathf.Clamp((bulletData.damage * 2), 0, Fuel.Value);
                return;
            }
            else if (bulletData.elementName == player1ElementResistance)
                Fuel.Value -= Mathf.Clamp((bulletData.damage / 2), 0, Fuel.Value);
            else
                Fuel.Value -= Mathf.Clamp(bulletData.damage, 0, Fuel.Value);
        }
    }
    public void CheckpointFuelGain()
    {
        Fuel.Value = Mathf.Clamp(Fuel.Value + checkpointFuelGain, Fuel.Value, maxFuel);
    }

    public void Death()
    {
        if (!IsHost || isDead.Value) return;

        Fuel.Value = 0;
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