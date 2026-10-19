using UnityEngine;

[CreateAssetMenu(fileName = "NewBulletData", menuName = "ScriptableObjects/Bullet Data")]
public class BulletData : ScriptableObject
{
    public string elementName;
    public GameObject bulletPrefab;
    public float speed;
    public float damage;
    public float shootingRate;
    public float lifespan;
    public bool gravity;
}
