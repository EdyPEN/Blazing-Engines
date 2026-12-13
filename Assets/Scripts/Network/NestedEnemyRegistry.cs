using System.Reflection;
using Unity.Netcode;
using UnityEngine;

public class NestedEnemyRegistry : MonoBehaviour
{
    [System.Serializable]
    public class Entry
    {
        public GameObject groupPrefab;
        public GameObject enemyPrefab;
    }

    public Entry[] entries;

    const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    static uint GetHash(NetworkObject networkObject)
    {
        FieldInfo field = typeof(NetworkObject).GetField("GlobalObjectIdHash", Flags);
        if (field != null)
            return (uint)field.GetValue(networkObject);

        PropertyInfo property = typeof(NetworkObject).GetProperty("GlobalObjectIdHash", Flags);
        if (property != null)
            return (uint)property.GetValue(networkObject);

        return 0;
    }

    void Start()
    {
        NetworkManager net = GetComponent<NetworkManager>();
        if (net == null) net = NetworkManager.Singleton;
        if (net == null) return;

        NetworkPrefabs prefabs = net.NetworkConfig.Prefabs;

        foreach (Entry entry in entries)
        {
            if (entry == null || entry.groupPrefab == null || entry.enemyPrefab == null) continue;

            if (!prefabs.Contains(entry.enemyPrefab))
                prefabs.Add(new NetworkPrefab { Prefab = entry.enemyPrefab });

            NetworkObject[] nested = entry.groupPrefab.GetComponentsInChildren<NetworkObject>(true);
            foreach (NetworkObject child in nested)
            {
                if (child.transform == entry.groupPrefab.transform) continue;

                uint hash = GetHash(child);
                if (hash == 0) continue;

                prefabs.Add(new NetworkPrefab
                {
                    Override = NetworkPrefabOverride.Hash,
                    SourceHashToOverride = hash,
                    OverridingTargetPrefab = entry.enemyPrefab
                });
            }
        }
    }
}