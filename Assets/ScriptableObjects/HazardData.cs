using UnityEngine;
using static ElementsScript;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "ScriptableObjects/Enemy Data")]
public class HazardData : ScriptableObject
{
    public Elements elementName;
    public Elements elementResistance;
    public Elements elementWeakness;
    public GameObject enemyPrefab;
    public GameObject trapPrefab;
    public int health;
    public int damage;
    public float attackRate;
    public int enemyDefeatedFuelGain;
}
