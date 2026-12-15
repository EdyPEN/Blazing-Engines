using Unity.Netcode;
using UnityEngine;

public class Player1EngineSound : NetworkBehaviour
{
    [SerializeField] private AudioSource engineAudio;
    [SerializeField] private Player1Movement movement;
    [SerializeField] private float minPitch = 0.8f;
    [SerializeField] private float maxPitch = 1.6f;
    [SerializeField] private float minVolume = 0.25f;
    [SerializeField] private float maxVolume = 0.8f;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (engineAudio == null)
            engineAudio = GetComponent<AudioSource>();

        if (movement == null)
            movement = GetComponent<Player1Movement>();

        if (IsOwner && engineAudio != null && engineAudio.clip != null)
        {
            engineAudio.loop = true;
            engineAudio.playOnAwake = false;
            engineAudio.Play();
        }
    }

    private void Update()
    {
        if (!IsOwner || engineAudio == null || movement == null || engineAudio.clip == null)
            return;

        if (!movement.enabled)
        {
            if (engineAudio.isPlaying)
                engineAudio.Stop();

            return;
        }

        if (!engineAudio.isPlaying)
            engineAudio.Play();

        float speedRange = Mathf.Max(0.01f, movement.maxBoostedSpeed - movement.minSpeed);
        float speed01 = Mathf.Clamp01((movement.currentSpeed - movement.minSpeed) / speedRange);

        engineAudio.pitch = Mathf.Lerp(minPitch, maxPitch, speed01);
        engineAudio.volume = Mathf.Lerp(minVolume, maxVolume, speed01);
    }

    public override void OnNetworkDespawn()
    {
        if (engineAudio != null && engineAudio.isPlaying)
            engineAudio.Stop();

        base.OnNetworkDespawn();
    }
}