using UnityEngine;

public class Ramp : MonoBehaviour
{
    [SerializeField] float lauchSpeed;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            other.attachedRigidbody.linearVelocity = new Vector3(other.attachedRigidbody.linearVelocity.x, lauchSpeed, other.attachedRigidbody.linearVelocity.z);
    }
}
