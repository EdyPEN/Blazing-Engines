using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    private EnemyData data;

    public void Initialize(EnemyData enemyData)
    {
        data = enemyData;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            return;

        if (collision.gameObject.CompareTag("ElementalHazard"))
            //collision.gameObject.GetComponent<ElementalDamage>().TakeDamage(data);

            Destroy(gameObject);
    }
}
