using UnityEngine;
using static HazardSpawner;

public class HazardBase : MonoBehaviour, IDamageable
{
    public HazardData data;
    private HazardType type;

    public float attackCooldown;
    public int currentHealth;

    public void Initialize(HazardType hazardType)
    {
        currentHealth = data.health;
        type = hazardType;
        attackCooldown = data.attackRate;
    }

    void Update()
    {
        if (data == null) return;
        if (type == HazardType.trap) return;

        attackCooldown -= Time.deltaTime;
        if (attackCooldown <= 0)
        {
            Attack();
            attackCooldown = data.attackRate;
        }
    }

    public void TakeDamage(BulletData bulletData)
    {
        if (bulletData.elementName == data.elementWeakness)
        {
            DeathAction();
        }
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
