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
    public bool isTryingToAttackPlayer;
    public bool shouldFollowPlayer;
    public float attackCooldown;
    public Vector3 distanceFromPlayerWhileFollowing;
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

    SkinnedMeshRenderer enemyMeshRenderer;
    MeshRenderer[] enemyMeshRenderer1;

    Rigidbody enemyRigidbody;

    public EnemyParent enemyParent;

    public AudioSource shootingAudioSource;
    public AudioClip shootingClip;

    public bool onlyHasMeleeAttack;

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
    public bool destroyOnImpact;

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

        if (type == HazardType.trap || !shouldFollowPlayer)
            Invoke(nameof(DeathActionInvoker), 50);

        if (type == HazardType.enemy)
        {
            player1Transform = player1.transform;
            player1Script = player1.GetComponent<Player1Movement>();
            player1Fuel = player1.GetComponent<Player1Fuel>();
            enemyRigidbody = GetComponent<Rigidbody>();
            smoothTrackingTimer = smoothTrackingDuration;
            if (GetComponentInChildren<SkinnedMeshRenderer>() != null)
            {
                enemyMeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
                enemyMeshRenderer.enabled = false;
            }
            else
            {
                enemyMeshRenderer1 = GetComponentsInChildren<MeshRenderer>(true);

                foreach (MeshRenderer meshRenderer in enemyMeshRenderer1)
                {
                    if (meshRenderer != null)
                        meshRenderer.enabled = false;
                }
            }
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

        if (type == HazardType.enemy && !isTryingToAttackPlayer) return;

        if (elementName == data.elementWeakness)
        {
            ScoreDestroyed();
            DeathAction(true);
            return;
        }
        else if (elementName == data.elementResistance)
            return;
        else
            currentHealth -= damage;

        if (currentHealth <= 0)
        {
            ScoreDestroyed();
            DeathAction(false);
        }
    }

    void ScoreDestroyed()
    {
        if (deathHandled) return;

        ScoreManager.AddHazard();
    }

    void EnemyBehavior()
    {
        if (player1Transform == null || player1Script == null) return;

        AttackCooldown();
    }

    void FacePlayer()
    {
        if (onlyHasMeleeAttack) return;

        Vector3 direction = player1Transform.position - enemyRigidbody.position;

        if (!shouldFollowPlayer)
            direction.y = 0f;

        if (direction.sqrMagnitude > Mathf.Epsilon)
            enemyRigidbody.MoveRotation(Quaternion.LookRotation(direction));
    }

    protected virtual void FixedUpdate()
    {
        if (!IsServer || type != HazardType.enemy) return;
        if (player1Transform == null || player1Script == null) return;

        if (transform.position.z < player1Transform.position.z - 5)
        {
            DeathAction(false, false);
            return;
        }

        if (enemyRigidbody == null) return;

        FacePlayer();
        TrackPlayer();
    }

    protected virtual void TrackPlayer()
    {
        if (transform.position.z - player1Transform.position.z > distanceFromPlayerWhileFollowing.z + smoothingDistance) return;

        isTryingToAttackPlayer = true;

        if (enemyMeshRenderer != null)
            enemyMeshRenderer.enabled = true;
        else
            foreach (var meshRenderer in enemyMeshRenderer1)
            {
                meshRenderer.enabled = true;
            }

        if (!shouldFollowPlayer) return;

        float targetX = player1Script.roadOffset + distanceFromPlayerWhileFollowing.x;
        float targetZ = player1Transform.position.z + distanceFromPlayerWhileFollowing.z;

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
                Vector3 target = new Vector3(
                    targetX,
                    player1Transform.position.y + distanceFromPlayerWhileFollowing.y,
                    targetZ);

                enemyRigidbody.linearVelocity =
                    (target - enemyRigidbody.position) / Time.fixedDeltaTime;
                return;
            }

            smoothTrackingTimer -= Time.fixedDeltaTime;

            float targetY = player1Transform.position.y + distanceFromPlayerWhileFollowing.y;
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

    protected virtual void AttackCooldown()
    {
        if (!isTryingToAttackPlayer) return;

        attackCooldown -= Time.deltaTime;

        if (attackCooldown <= 0)
        {
            AttackType();
            attackCooldown = data.attackRate;
        }
    }

    protected virtual void AttackType()
    {
        if (onlyHasMeleeAttack)
            MeleeAttack();
        else
            ShootCurrentElement();
    }


    void MeleeAttack()
    {
        shouldFollowPlayer = false;
        Invoke(nameof(Dash), 0.3f);

        if (enemyParent != null)
            enemyParent.KillParent();
        Invoke(nameof(DeathActionInvoker), 5);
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

        shootingAudioSource.PlayOneShot(shootingClip);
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
    public virtual void DeathAction(bool killedByWeakness, bool killedByPlayer)
    {
        if (killedByPlayer)
        {
            DeathAction(false);
            return;
        }

        if (deathHandled) return;

        if (killedByWeakness && enemyParent != null)
            enemyParent.KillChildren();

        deathHandled = true;

        if (NetworkObject != null && NetworkObject.IsSpawned)
            NetworkObject.Despawn();
        else
            Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

        Player1Movement player = other.GetComponentInParent<Player1Movement>();
        if (player == null) return;

        tickTimer = 0f;
        ApplyElementEffects(player, GetPlayerFuel(player, other));

        if (type == HazardType.trap && !destroyOnImpact) return;

        if (enemyParent != null)
            enemyParent.KillParent();
        DeathAction(false, false);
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
            ApplyElementEffects(player, GetPlayerFuel(player, other));
        }
    }

    Player1Fuel GetPlayerFuel(Player1Movement player, Collider other)
    {
        Player1Fuel fuel = other.GetComponentInParent<Player1Fuel>();
        if (fuel == null) fuel = player.GetComponentInParent<Player1Fuel>();
        if (fuel == null) fuel = player.GetComponentInChildren<Player1Fuel>();
        if (fuel == null) fuel = FindFirstObjectByType<Player1Fuel>();
        return fuel;
    }

    public Vector3 AimVelocity =>
        type == HazardType.enemy && player1Script != null
            ? player1Script.Velocity
            : Vector3.zero;

    public bool IsEnemy => type == HazardType.enemy;

    void ApplyElementEffects(Player1Movement player, Player1Fuel fuel)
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

    private void DeathActionInvoker()
    {
        DeathAction(false, false);
    }

    private void Dash()
    {
        enemyRigidbody.linearVelocity = Vector3.back * 16;
    }
}