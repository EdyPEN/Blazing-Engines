using UnityEngine;
using UnityEngine.InputSystem;
using static ElementsScript;
using static HazardSpawner;
using Unity.Netcode;

public class HazardBase : NetworkBehaviour, IDamageable
{
    public HazardData data;
    [SerializeField] private HazardType type;

    [Header ("General")]
    public int currentHealth;

    [Header("Enemy Specific")]
    public bool attack;
    public float attackCooldown;
    public Vector3 distanceFromPlayer;
    public Transform player1Transform;
    Player1Movement player1Script;
    public BulletData[] elementBulletsData;
    public Transform shootingPoint;


    [Header("Trap Specific")]
    public int damage = 10;
    [Range(0f, 1f)] public float slowAmount = 0.3f;
    public float slowDuration = 2f;
    [Range(0f, 1f)] public float tractionLoss = 0f;
    [Range(0f, 1f)] public float neutralDamageMultiplier = 0.5f;
    [Range(0f, 1f)] public float neutralSlowMultiplier = 0.25f;
    public float tickRate = 1f;
    float tickTimer;

    protected virtual Elements PlayerWeakElement => default;
    protected virtual bool DamageOverTime => false;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
    }

    public void Initialize(HazardType hazardType, GameObject player1)
    {
        OnNetworkSpawn();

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
        if (data == null) return;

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
        if (transform.position.z - player1Transform.position.z <= distanceFromPlayer.z)
        {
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
            ShootCurrentElement();
            attackCooldown = data.attackRate;
        }
    }
    void ShootCurrentElement()
    {
        if (player1Transform == null || player1Script == null || shootingPoint == null) return;

        int bulletIndex = (int)data.elementName;
        if (elementBulletsData == null ||
            bulletIndex < 0 ||
            bulletIndex >= elementBulletsData.Length ||
            elementBulletsData[bulletIndex] == null)
        {
            return;
        }

        BulletData activeData = elementBulletsData[bulletIndex];
        Vector3 targetPoint = BulletAiming.GetInterceptPoint(
            shootingPoint.position,
            player1Transform.position,
            player1Script.Velocity,
            activeData.speed,
            activeData.lifespan);

        Vector3 shootDirection = (targetPoint - shootingPoint.position).normalized;
        if (shootDirection.sqrMagnitude <= Mathf.Epsilon) return;

        GameObject bulletObj = Instantiate(activeData.bulletPrefab, shootingPoint.position, Quaternion.identity);
        bulletObj.transform.rotation = Quaternion.LookRotation(shootDirection);

        if (bulletObj.TryGetComponent<BulletBehavior>(out BulletBehavior behavior))
        {
            behavior.Initialize(activeData, shootDirection);
        }
    }

    protected virtual void DeathAction() 
    {
        if (type == HazardType.trap)
            Destroy(gameObject);

        // Player.score++;
    }

    void OnTriggerEnter(Collider other)
    {
        if (type != HazardType.trap) return;
 
        Player1Movement player = other.GetComponentInParent<Player1Movement>();
        if (player == null) return;
 
        tickTimer = 0f;
        //ApplyTrapEffects(player);
    }
 
    void OnTriggerStay(Collider other)
    {
        if (type != HazardType.trap || !DamageOverTime) return;
 
        Player1Movement player = other.GetComponentInParent<Player1Movement>();
        if (player == null) return;
 
        tickTimer += Time.deltaTime;
        if (tickTimer >= tickRate)
        {
            tickTimer = 0f;
            //ApplyTrapEffects(player);
        }
    }
 
    //void ApplyTrapEffects(Player1Movement player)
    //{
    //    Elements playerElement = player.currentElement;
 
    //    if (playerElement == data.elementWeakness)
    //    {
    //        Debug.Log(name + " resisted");
    //        return;
    //    }
 
    //    bool isWeak = playerElement == PlayerWeakElement;
    //    float damageMultiplier = isWeak ? 1f : neutralDamageMultiplier;
    //    float slowMultiplier = isWeak ? 1f : neutralSlowMultiplier;
 
    //    int finalDamage = Mathf.RoundToInt(damage * damageMultiplier);
    //    float finalSlow = slowAmount * slowMultiplier;
    //    float finalTractionLoss = tractionLoss * slowMultiplier;
 
    //    Debug.Log(name + " hit player for " + finalDamage);
    //    player.TakeDamage(finalDamage);
    //    player.ApplyTractionLoss(finalTractionLoss, slowDuration);
    //    player.ApplySlow(finalSlow, slowDuration);
    //}

    public Vector3 AimVelocity =>
        type == HazardType.enemy && player1Script != null
            ? player1Script.Velocity
            : Vector3.zero;
}