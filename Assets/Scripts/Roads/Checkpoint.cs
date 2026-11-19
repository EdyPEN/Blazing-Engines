using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private Player1Fuel player1Fuel;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (player1Fuel == null)
                player1Fuel = collision.GetComponent<Player1Fuel>();

            player1Fuel.CheckpointFuelGain();

        }
    }
}
