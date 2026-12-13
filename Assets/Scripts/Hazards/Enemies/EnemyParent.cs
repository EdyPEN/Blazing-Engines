using Unity.Netcode;
using UnityEngine;
using static HazardSpawner;

public class EnemyParent : NetworkBehaviour
{
    public HazardBase[] enemyChildren;

    public override void OnNetworkSpawn()
    {
        if (IsServer) return;

        for (int i = 0; i < enemyChildren.Length; i++)
        {
            if (enemyChildren[i] == null) continue;

            foreach (Renderer childRenderer in enemyChildren[i].GetComponentsInChildren<Renderer>(true))
                childRenderer.enabled = false;
        }
    }

    public void Initialize(HazardType hazardType, GameObject player1)
    {
        for (int i = 0; i < enemyChildren.Length; i++)
            enemyChildren[i].Initialize(hazardType, player1);

        AssignLightningAttackCooldowns();

        for (int i = 0; i < enemyChildren.Length; i++)
        {
            NetworkObject childObject = enemyChildren[i].gameObject.GetComponent<NetworkObject>();
            childObject.AutoObjectParentSync = false;
            childObject.Spawn();
        }
    }

    void AssignLightningAttackCooldowns()
    {
        if (enemyChildren == null || enemyChildren.Length != 3)
            return;

        for (int i = 0; i < enemyChildren.Length; i++)
        {
            if (enemyChildren[i] == null || !enemyChildren[i].onlyHasMeleeAttack)
                return;
        }

        int[] randomizedIndices = { 0, 1, 2 };

        for (int i = 0; i < randomizedIndices.Length; i++)
        {
            int randomIndex = Random.Range(i, randomizedIndices.Length);
            int temporaryIndex = randomizedIndices[i];
            randomizedIndices[i] = randomizedIndices[randomIndex];
            randomizedIndices[randomIndex] = temporaryIndex;
        }

        enemyChildren[randomizedIndices[0]].attackCooldown = 1f;
        enemyChildren[randomizedIndices[1]].attackCooldown = 2f;
        enemyChildren[randomizedIndices[2]].attackCooldown = 3f;
    }

    public void KillChildren()
    {
        for (int i = 0; i < enemyChildren.Length; i++)
        {
            if (enemyChildren[i] != null)
                enemyChildren[i].DeathAction(false);
        }

        GetComponent<NetworkObject>().Despawn(true);
    }

    public void KillParent()
    {
        GetComponent<NetworkObject>().Despawn(true);
    }
}