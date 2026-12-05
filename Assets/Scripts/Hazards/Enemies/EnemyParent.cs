using Unity.Netcode;
using UnityEngine;
using static HazardSpawner;

public class EnemyParent : NetworkBehaviour
{
    public IceEnemy[] enemyChildren;

    public void KillChildren()
    {
        for (int i = 0; i < enemyChildren.Length; i++)
        {
            if (enemyChildren[i] != null)
                enemyChildren[i].GetComponent<NetworkObject>().Despawn(true);
        }

        GetComponent<NetworkObject>().Despawn(true);
    }

    public void Initialize(HazardType hazardType, GameObject player1) 
    {
        for (int i = 0; i < enemyChildren.Length; i++)
        {
            enemyChildren[i].Initialize(hazardType, player1);
            enemyChildren[i].gameObject.GetComponent<NetworkObject>().Spawn();
        }
    }
}
