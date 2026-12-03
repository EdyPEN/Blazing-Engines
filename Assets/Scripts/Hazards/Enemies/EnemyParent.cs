using UnityEngine;
using Unity.Netcode;

public class EnemyParent : NetworkBehaviour
{
    public GameObject[] enemyChildren;
    public Transform player1Transform;
    public Player1Fuel player1Fuel;

    private void Start()
    {
        for (int i = 0; i < enemyChildren.Length; i++)
        {
            IceEnemy enemy = enemyChildren[i].GetComponent<IceEnemy>();
            enemy.player1Transform = player1Transform;
            enemy.player1Fuel = player1Fuel;
        }
    }

    public void KillChildren()
    {
        Destroy(gameObject);
    }

}
