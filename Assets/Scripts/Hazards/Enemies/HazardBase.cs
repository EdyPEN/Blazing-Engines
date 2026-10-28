using UnityEngine;
using static EnemySpawner;

public class HazardBase : MonoBehaviour, IDamageable
{
    private HazardData data;
    public HazardData hazardData;
    public HazardType type;

    public float attackCooldown;
    public int currentHealth;

    public void Initialize(HazardData hazardData, HazardType hazardType)
    {
        data = hazardData;
        currentHealth = hazardData.health;
        type = hazardType;
        attackCooldown = hazardData.attackRate;
    }

    void Update()
    {
        if (data == null) return;
        if (type == HazardType.trap) return;

        attackCooldown -= Time.deltaTime;
        if (attackCooldown <= 0)
        {
            Attack();
            attackCooldown = hazardData.attackRate;
        }
    }

    public void TakeDamage(BulletData bulletData)
    {
        if (bulletData.elementName == data.elementWeakness)
            DeathAction();
        else
            currentHealth -= bulletData.damage;

        if (currentHealth <= 0)
            DeathAction();
    }

    protected virtual void Attack()
    {
        Debug.Log("Enemy Attacked");
    }

    protected virtual void DeathAction() 
    {
        // Player.score++;
        Debug.Log("Hazard Died");
    }
}
