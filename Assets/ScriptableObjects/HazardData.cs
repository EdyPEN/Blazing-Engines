using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "ScriptableObjects/Enemy Data")]
public class HazardData : ScriptableObject
{
    public string elementName;
    public string elementWeakness;
    public GameObject enemyPrefab;
    public GameObject trapPrefab;
    public int health;
    public int damage;
    public float attackRate;
}
