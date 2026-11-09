using UnityEngine;
using Unity.Netcode;

public enum BulletTeam
{
    Player,
    Enemy
}

public class BulletBehavior : NetworkBehaviour
{
    private BulletData data;
    private Rigidbody rb;
    private BulletTeam team;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Initialize(BulletData bulletData, Vector3 direction, BulletTeam firingTeam)
    {
        OnNetworkSpawn();
        data = bulletData;
        team = firingTeam;

        if (rb != null)
            rb.linearVelocity = direction * data.speed;

        Destroy(gameObject, data.lifespan);
    }

    void OnTriggerEnter(Collider collision)
    {
        if (IsFriendly(collision))
            return;

        if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable))
            damageable.TakeDamage(data);

        Destroy(gameObject);
    }

    bool IsFriendly(Collider collision)
    {
        if (team == BulletTeam.Player)
            return collision.GetComponentInParent<Player1Movement>() != null;

        HazardBase hazard = collision.GetComponentInParent<HazardBase>();
        return hazard != null && hazard.IsEnemy;
    }
}
