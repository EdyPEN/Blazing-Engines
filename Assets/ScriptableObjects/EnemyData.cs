using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "ScriptableObjects/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string elementName;
    public string elementWeakness;
    public GameObject enemyPrefab;
    public float health;
    public float damage;
    public float shootingRate;
}
