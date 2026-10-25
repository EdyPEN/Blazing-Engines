using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    private EnemyData data;
    public int currentHealth;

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

    public void DeathAction()
    {

    }
}
