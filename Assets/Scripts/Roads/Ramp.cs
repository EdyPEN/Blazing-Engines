using UnityEngine;

public class Ramp : MonoBehaviour
{
    [SerializeField] float lauchHeight;
    [SerializeField] float speedBoost;
    [SerializeField] float boostDuration;

    private void OnTriggerEnter(Collider other)
    {
        other.attachedRigidbody.linearVelocity = new Vector3(other.attachedRigidbody.linearVelocity.x, lauchHeight, other.attachedRigidbody.linearVelocity.z);
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Player1Movement>().Boosting(boostDuration, speedBoost);
            ScoreManager.AddRamp();
        }
    }
}
