using UnityEngine;
using UnityEngine.InputSystem;

public class EnemySpawner : MonoBehaviour
{
    public EnemyData[] elementEnemies;
    public int currentElementIndex = 0;
    public Transform spawnPoint;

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

        GameObject enemyObj = Instantiate(activeData.enemyPrefab, spawnPoint.position, Quaternion.identity);

        if (enemyObj.TryGetComponent<EnemyBase>(out EnemyBase enemyBase))
            enemyBase.Initialize(activeData);
    }
}
