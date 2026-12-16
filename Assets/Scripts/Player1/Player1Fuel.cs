using System;
using Unity.Netcode;
using UnityEngine;
using static ElementsScript;
using static Player1ElementSwitch;

public class Player1Fuel : NetworkBehaviour, IDamageable
{
    [SerializeField] private NetworkVariable<float> Fuel = new NetworkVariable<float>(100);
    public static NetworkVariable<bool> isDead = new NetworkVariable<bool>(false);

    [SerializeField] private float maxFuel;
    [SerializeField] private float fuelLossRate;
    [SerializeField] private float checkpointFuelGain;

    public Camera player1Camera;
    [SerializeField] private AudioSource deathAudioSource;
    [SerializeField] private AudioClip deathClip;

    private void Start()
    {
        if (!IsHost) return;

        Fuel.Value = maxFuel;
        isDead.Value = false;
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

    public void TakeDamage(Elements elementName, int damage)
    {
        if (Fuel.Value > 0)
        {
            if (elementName == player1ElementWeakness)
            {
                Fuel.Value -= Mathf.Clamp((damage * 2), 0, Fuel.Value);
                return;
            }
            else if (elementName == player1ElementResistance)
                Fuel.Value -= Mathf.Clamp((damage / 2), 0, Fuel.Value);
            else
                Fuel.Value -= Mathf.Clamp(damage, 0, Fuel.Value);
        }
    }

    public void LoseFuel(float amount)
    {
        if (!IsHost) return;

        if (Fuel.Value > 0)
            Fuel.Value -= Mathf.Clamp(amount, 0, Fuel.Value);
    }

    public void CheckpointFuelGain()
    {
        if (!IsHost) return;

        Fuel.Value = Mathf.Clamp(Fuel.Value + checkpointFuelGain, Fuel.Value, maxFuel);
        ScoreManager.AddCheckpoint();
    }

    public void StopForLeave()
    {
        if (!IsHost || isDead.Value) return;

        isDead.Value = true;
        GetComponent<Player1Movement>().enabled = false;
        player1Camera.GetComponent<Player1CameraMovement>().enabled = false;
    }

    public void Death()
    {
        if (!IsHost || isDead.Value) return;

        Fuel.Value = 0;
        isDead.Value = true;
        ScoreManager.EndGame();
        ApplyDeathVisual(true);
        PlayDeathAudio();

        GetComponent<Player1Movement>().enabled = false;
        foreach (Collider c in GetComponentsInChildren<Collider>())
            c.excludeLayers = 0;
        player1Camera.GetComponent<Player1CameraMovement>().enabled = false;
    }

    public void GainFuel(float enemyFuelGain)
    {
        if (!IsHost || isDead.Value) return;

        Fuel.Value = Mathf.Clamp(Fuel.Value + enemyFuelGain, 0f, maxFuel);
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

    void PlayDeathAudio()
    {
        if (deathAudioSource != null && deathClip != null)
            deathAudioSource.PlayOneShot(deathClip);
    }
}