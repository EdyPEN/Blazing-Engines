using UnityEngine;

public class EnemyBase : MonoBehaviour, IDamageable
{
    private EnemyData data;
    public int currentHealth;

    public EnemyData enemyData;
    public bool canAttack;
    public float shootingCooldown;

    void Update()
    {
        shootingCooldown += Time.deltaTime;
        if (shootingCooldown >= enemyData.shootingRate)
        {
            shootingCooldown = 0;
        }
    }

    public void Initialize(EnemyData enemyData)
    {
        data = enemyData;
        currentHealth = enemyData.health;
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

    protected virtual void DeathAction() 
    {
        // Player.score++;
        Debug.Log("Enemy Died");
    }
}
