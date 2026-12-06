using System.Collections;
using Unity.Netcode;
using UnityEngine;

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
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer && data != null)
            StartCoroutine(DespawnAfter(data.lifespan));
    }

    IEnumerator DespawnAfter(float lifespan)
    {
        yield return new WaitForSeconds(lifespan);

        if (IsServer && IsSpawned)
            NetworkObject.Despawn(true);
    }

    void OnTriggerEnter(Collider collision)
    {
        if (!IsServer || !IsSpawned)
            Debug.Log("Bullet " + data.elementName + " touched " + collision.name + " (" + collision.gameObject.layer + ")");
            return;

        BulletBehavior otherBullet = collision.GetComponentInParent<BulletBehavior>();
        if (otherBullet != null && otherBullet.team == team)
            return;

        if (IsFriendly(collision))
            return;

        if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable))
            damageable.TakeDamage(data.elementName, data.damage);

        NetworkObject.Despawn(true);
    }

    bool IsFriendly(Collider collision)
    {
        if (team == BulletTeam.Player)
            return collision.GetComponentInParent<Player1Movement>() != null;

        HazardBase hazard = collision.GetComponentInParent<HazardBase>();
        return hazard != null && hazard.IsEnemy;
    }
}
