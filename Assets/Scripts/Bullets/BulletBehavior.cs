using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    private BulletData data;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Initialize(BulletData bulletData, Vector3 direction)
    {
        data = bulletData;

        if (rb != null)
        {
            rb.linearVelocity = direction * data.speed;
        }

        Destroy(gameObject, data.lifespan);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            return;

        if (collision.gameObject.CompareTag("Enemy"))
            collision.gameObject.GetComponent<EnemyBehavior>().TakeDamage(data);

        if (collision.gameObject.CompareTag("ElementalTrap"))
            //collision.gameObject.GetComponent<TrapBehavior>().TakeDamage(data);

        Destroy(gameObject);
    }
}
