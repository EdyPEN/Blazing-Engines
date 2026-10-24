using UnityEngine;
using UnityEngine.InputSystem;

public class EnemySpawner : MonoBehaviour
{
    public EnemyData[] elementEnemies;
    public int currentElementIndex = 0;
    public Transform shootingPoint;

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            SpawnEnemyOfCurrentElement();
        }
    }

    void SpawnEnemyOfCurrentElement()
    {
        if (elementEnemies.Length == 0 || elementEnemies[currentElementIndex] == null) return;

        EnemyData activeData = elementEnemies[currentElementIndex];

        GameObject enemyObj = Instantiate(activeData.enemyPrefab, shootingPoint.position, Quaternion.identity);

        if (enemyObj.TryGetComponent<EnemyBehavior>(out EnemyBehavior behavior))
        {
            behavior.Initialize(activeData);
        }
    }
}
