using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "ScriptableObjects/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string elementName;
    public string elementWeakness;
    public GameObject enemyPrefab;
    public int health;
    public int damage;
    public float shootingRate;
}
