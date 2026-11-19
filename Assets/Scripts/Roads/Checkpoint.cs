using UnityEngine;
using Unity.Netcode;

public class Checkpoint : NetworkBehaviour
{
    private Player1Fuel player1Health;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsHost) return;

        if (collision.CompareTag("Player"))
        {
            if (player1Health == null)
                player1Health = GetComponent<Player1Fuel>();

            player1Health.CheckpointFuelGain();

        }
    }
}
