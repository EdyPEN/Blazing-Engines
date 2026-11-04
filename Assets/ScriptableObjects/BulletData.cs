using UnityEngine;
using static ElementsScript;

[CreateAssetMenu(fileName = "NewBulletData", menuName = "ScriptableObjects/Bullet Data")]
public class BulletData : ScriptableObject
{
    public Elements elementName;
    public GameObject bulletPrefab;
    public float speed;
    public int damage;
    public float shootingRate;
    public float lifespan;
}
