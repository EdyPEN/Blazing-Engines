using UnityEngine;
using static HazardSpawner;

public class HazardBase : MonoBehaviour, IDamageable
{
    public HazardData data;
    [SerializeField] private HazardType type;

    [Header ("General")]
    public int currentHealth;

    [Header ("Enemy Specific")]
    public float attackCooldown;
    public Vector3 distanceFromPlayer;
    public Transform player1Transform;
    Player1Movement player1Script;

    public void Initialize(HazardType hazardType, GameObject player1)
    {
        currentHealth = data.health;
        type = hazardType;

        if (type == HazardType.enemy)
        {
            attackCooldown = data.attackRate;
            player1Transform = player1.transform;
            player1Script = player1.GetComponent<Player1Movement>();
        }
    }

    public void Update()
    {
        //if (data == null) return;

        if (type == HazardType.enemy)
            EnemyBehavior();
    }

    public void TakeDamage(BulletData bulletData)
    {
        if (bulletData.elementName == data.elementWeakness)
        {
            DeathAction();
            return;
        }
        else
            currentHealth -= bulletData.damage;

        if (currentHealth <= 0)
            DeathAction();
    }

    void EnemyBehavior()
    {
        TrackPlayer();
        Attack();
    }


    protected virtual void TrackPlayer()
    {
        Debug.Log("track is running");
        if (transform.position.z - player1Transform.position.z <= distanceFromPlayer.z)
        {
            Debug.Log("if is running");
            transform.position = new Vector3
            (
                player1Script.roadOffset + distanceFromPlayer.x,
                player1Transform.position.y + distanceFromPlayer.y,
                player1Transform.position.z + distanceFromPlayer.z
            );
        }
    }

    protected virtual void Attack()
    {
        attackCooldown -= Time.deltaTime;
        if (attackCooldown <= 0)
        {
            Debug.Log("Enemy Attacked");
            attackCooldown = data.attackRate;
        }
    }

    protected virtual void DeathAction() 
    {
        // Player.score++;
        Debug.Log("Hazard Died");
    }
}
