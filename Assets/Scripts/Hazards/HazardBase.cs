using Unity.Netcode;
using UnityEngine;
using static ElementsScript;
using static HazardSpawner;
using static Player1ElementSwitch;

public class HazardBase : NetworkBehaviour, IDamageable
{
    public HazardData data;
    [SerializeField] private HazardType type;

    [Header("General")]
    public int currentHealth;

    [Header("Enemy Specific")]
    public bool isFlyingEnemy;
    public bool trackingPlayer;
    public bool trackPlayer;
    public float attackCooldown;
    public Vector3 distanceFromPlayer;
    public Transform player1Transform;
    Player1Movement player1Script;
    public Player1Fuel player1Fuel;
    public BulletData elementBulletData;
    public Transform shootingPoint;
    [SerializeField] float trackingSpeed;
    [SerializeField] float trackingResponsiveness;
    [SerializeField] float smoothTrackingDuration;
    [SerializeField] float smoothingDistance;
    float smoothTrackingTimer;
    Color enemyInitialColor;

    MeshRenderer enemyMeshRenderer;

    Rigidbody enemyRigidbody;

    public EnemyParent enemyParent;

    [Header("Trap Specific")]
    public int damage = 10;
    [Range(0f, 1f)] public float slowAmount = 0.3f;
    public float slowDuration = 2f;
    [Range(0f, 5f)] public float trapTraction = 0f;
    [Range(0f, 1f)] public float neutralDamageMultiplier = 0.5f;
    [Range(0f, 1f)] public float neutralSlowMultiplier = 0.25f;
    public float specialDuration = 1.5f;
    public float tickRate = 1f;
    float tickTimer;

    private bool deathHandled;

    protected virtual Elements PlayerWeakElement => default;
    protected virtual bool DamageOverTime => false;

    protected virtual void Awake()
    {
        Values();
    }

    protected virtual void Values() { }

    protected virtual void ApplySpecialEffects(Player1Movement player) { }

    public void Initialize(HazardType hazardType, GameObject player1)
    {
        currentHealth = data.health;
        type = hazardType;

        if (type == HazardType.enemy)
        {
            player1Transform = player1.transform;
            player1Script = player1.GetComponent<Player1Movement>();
            player1Fuel = player1.GetComponent<Player1Fuel>();
            enemyRigidbody = GetComponent<Rigidbody>();
            smoothTrackingTimer = smoothTrackingDuration;
            enemyMeshRenderer = GetComponent<MeshRenderer>();
            enemyInitialColor = enemyMeshRenderer.material.color;
            enemyMeshRenderer.material.color = new Color(
                enemyMeshRenderer.material.color.r,
                enemyMeshRenderer.material.color.g,
                enemyMeshRenderer.material.color.b,
                0);
        }
    }

    public void Update()
    {
        if (!IsServer) return;

        if (type == HazardType.enemy)
            EnemyBehavior();
    }

    public void TakeDamage(Elements elementName, int damage)
    {
        if (!IsServer) return;

        if (!trackingPlayer) return;

        if (elementName == data.elementWeakness)
        {
            DeathAction(true);
            return;
        }
        else
            currentHealth -= damage;

        if (currentHealth <= 0)
            DeathAction(false);
    }

    void EnemyBehavior()
    {
        if (player1Transform == null || player1Script == null) return;
        Attack();
    }

    protected virtual void FixedUpdate()
    {
        if (!IsServer || type != HazardType.enemy) return;
        if (player1Transform == null || player1Script == null || enemyRigidbody == null) return;

        TrackPlayer();
    }

    protected virtual void TrackPlayer()
    {
        if (transform.position.z - player1Transform.position.z > distanceFromPlayer.z + smoothingDistance) return;

        trackingPlayer = true;

        enemyMeshRenderer.material.color = enemyInitialColor;

        if (!trackPlayer) return;

        float targetX = player1Script.roadOffset + distanceFromPlayer.x;
        float targetZ = player1Transform.position.z + distanceFromPlayer.z;

        float horizontalError = targetX - enemyRigidbody.position.x;
        float forwardError = targetZ - enemyRigidbody.position.z;

        float targetVelocityX = Mathf.Clamp(
            horizontalError * trackingResponsiveness,
            -trackingSpeed,
            trackingSpeed);


        float targetVelocityZ = Mathf.Clamp(
            player1Script.Velocity.z + forwardError * trackingResponsiveness,
            -trackingSpeed,
            trackingSpeed);

        if (isFlyingEnemy)
        {
            if (smoothTrackingTimer <= 0)
            {
                enemyRigidbody.position = new Vector3(
                    targetX,
                    player1Transform.position.y + distanceFromPlayer.y,
                    targetZ);

                enemyRigidbody.linearVelocity = Vector3.zero;
                return;
            }

            smoothTrackingTimer -= Time.fixedDeltaTime;

            float targetY = player1Transform.position.y + distanceFromPlayer.y;
            float verticalError = targetY - enemyRigidbody.position.y;

            float targetVelocityY = Mathf.Clamp(
                verticalError * trackingResponsiveness,
                -trackingSpeed,
                trackingSpeed);

            enemyRigidbody.linearVelocity = new Vector3(
                targetVelocityX,
                targetVelocityY,
                targetVelocityZ);
        }
        else
            enemyRigidbody.linearVelocity = new Vector3(
                targetVelocityX,
                enemyRigidbody.linearVelocity.y,
                targetVelocityZ);
    }

    protected virtual void Attack()
    {
        if (!trackingPlayer) return;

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
        if (elementBulletData == null || elementBulletData.bulletPrefab == null) return;

        Vector3 targetVelocity = new Vector3(0f, 0f, player1Script.Velocity.z);

        Vector3 targetPoint = BulletAiming.GetInterceptPoint(
            shootingPoint.position,
            player1Transform.position,
            targetVelocity,
            elementBulletData.speed,
            elementBulletData.lifespan);

        Vector3 shootDirection = (targetPoint - shootingPoint.position).normalized;
        if (shootDirection.sqrMagnitude <= Mathf.Epsilon) return;

        //GameObject bulletObj = Instantiate(
        //    elementBulletData.bulletPrefab,
        //    shootingPoint.position,
        //    Quaternion.identity);
        GameObject bulletObj = BulletPool.Spawn(
            elementBulletData.bulletPrefab,
            shootingPoint.position,
            Quaternion.identity);
        bulletObj.transform.rotation = Quaternion.LookRotation(shootDirection);

        if (!bulletObj.TryGetComponent<NetworkObject>(out NetworkObject networkObject) ||
            !bulletObj.TryGetComponent<BulletBehavior>(out BulletBehavior behavior))
        {
            Debug.LogError("Enemy bullet prefab needs a root NetworkObject and BulletBehavior.", elementBulletData.bulletPrefab);
            Destroy(bulletObj);
            return;
        }

        behavior.Initialize(elementBulletData, shootDirection, BulletTeam.Enemy);
        networkObject.Spawn();
    }

    public virtual void DeathAction(bool killedByWeakness)
    {
        if (deathHandled) return;

        if (killedByWeakness && enemyParent != null)
            enemyParent.KillChildren();

        deathHandled = true;


        if (type == HazardType.enemy && player1Transform != null)
            player1Fuel.GainFuel(data.enemyDefeatedFuelGain);

        if (NetworkObject != null && NetworkObject.IsSpawned)
            NetworkObject.Despawn();
        else
            Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsServer || type != HazardType.trap) return;

        Player1Movement player = other.GetComponentInParent<Player1Movement>();
        if (player == null) return;

        tickTimer = 0f;
        ApplyTrapEffects(player, other.GetComponentInParent<Player1Fuel>());
    }

    void OnTriggerStay(Collider other)
    {
        if (!IsServer || type != HazardType.trap || !DamageOverTime) return;

        Player1Movement player = other.GetComponentInParent<Player1Movement>();
        if (player == null) return;

        tickTimer += Time.deltaTime;
        if (tickTimer >= tickRate)
        {
            tickTimer = 0f;
            ApplyTrapEffects(player, other.GetComponentInParent<Player1Fuel>());
        }
    }

    public Vector3 AimVelocity =>
        type == HazardType.enemy && player1Script != null
            ? player1Script.Velocity
            : Vector3.zero;

    public bool IsEnemy => type == HazardType.enemy;

    void ApplyTrapEffects(Player1Movement player, Player1Fuel fuel)
    {
        Elements playerElement = player1CurrentElement;

        bool isWeak = playerElement == player1ElementWeakness;
        float slowMultiplier = isWeak ? 1f : neutralSlowMultiplier;

        float finalSlow = slowAmount * slowMultiplier;
        float finalTractionLoss = trapTraction / slowMultiplier;

        if (fuel != null)
            fuel.TakeDamage(data.elementName, data.damage);

        if (finalTractionLoss > 0f)
            player.ApplyTraction(finalTractionLoss, slowDuration);

        if (finalSlow > 0f)
            player.ApplySlow(finalSlow, slowDuration);

        ApplySpecialEffects(player);
    }
}