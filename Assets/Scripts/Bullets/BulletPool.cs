using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [System.Serializable]
    public class PoolEntry
    {
        public GameObject prefab;
        public int size = 5;
    }

    public static BulletPool Instance { get; private set; }

    [SerializeField] private PoolEntry[] entries;

    private readonly Dictionary<GameObject, Queue<NetworkObject>> pools = new Dictionary<GameObject, Queue<NetworkObject>>();
    private readonly Dictionary<GameObject, List<NetworkObject>> inUse = new Dictionary<GameObject, List<NetworkObject>>();
    private readonly List<GameObject> registered = new List<GameObject>();

    void Awake()
    {
        Instance = this;
    }

    IEnumerator Start()
    {
        while (NetworkManager.Singleton == null)
            yield return null;

        foreach (PoolEntry entry in entries)
        {
            GameObject prefab = entry.prefab;
            if (prefab == null || pools.ContainsKey(prefab)) continue;

            Queue<NetworkObject> queue = new Queue<NetworkObject>();
            pools[prefab] = queue;
            inUse[prefab] = new List<NetworkObject>();

            for (int i = 0; i < entry.size; i++)
                queue.Enqueue(Create(prefab));

            NetworkManager.Singleton.PrefabHandler.AddHandler(prefab, new Handler(this, prefab));
            registered.Add(prefab);
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (NetworkManager.Singleton == null) return;

        foreach (GameObject prefab in registered)
            NetworkManager.Singleton.PrefabHandler.RemoveHandler(prefab);
    }

    public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (Instance == null || !Instance.pools.ContainsKey(prefab))
            return Instantiate(prefab, position, rotation);

        return Instance.Take(prefab, position, rotation, true).gameObject;
    }

    NetworkObject Create(GameObject prefab)
    {
        GameObject obj = Instantiate(prefab, transform);
        obj.SetActive(false);
        return obj.GetComponent<NetworkObject>();
    }

    NetworkObject Take(GameObject prefab, Vector3 position, Quaternion rotation, bool recycleOldest)
    {
        Queue<NetworkObject> queue = pools[prefab];
        List<NetworkObject> active = inUse[prefab];

        if (recycleOldest)
        {
            while (queue.Count == 0 && active.Count > 0)
            {
                NetworkObject oldest = active[0];
                active.RemoveAt(0);

                if (oldest != null && oldest.IsSpawned)
                    oldest.Despawn(true);
            }
        }

        NetworkObject networkObject = queue.Count > 0 ? queue.Dequeue() : Create(prefab);

        networkObject.transform.SetPositionAndRotation(position, rotation);
        networkObject.gameObject.SetActive(true);

        if (networkObject.TryGetComponent(out Rigidbody rb))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        active.Add(networkObject);
        return networkObject;
    }

    void Return(GameObject prefab, NetworkObject networkObject)
    {
        networkObject.gameObject.SetActive(false);
        networkObject.transform.SetParent(transform);

        if (inUse.TryGetValue(prefab, out List<NetworkObject> active))
            active.Remove(networkObject);

        if (pools.TryGetValue(prefab, out Queue<NetworkObject> queue))
            queue.Enqueue(networkObject);
    }

    private class Handler : INetworkPrefabInstanceHandler
    {
        private readonly BulletPool pool;
        private readonly GameObject prefab;

        public Handler(BulletPool pool, GameObject prefab)
        {
            this.pool = pool;
            this.prefab = prefab;
        }

        public NetworkObject Instantiate(ulong ownerClientId, Vector3 position, Quaternion rotation)
        {
            return pool.Take(prefab, position, rotation, false);
        }

        public void Destroy(NetworkObject networkObject)
        {
            pool.Return(prefab, networkObject);
        }
    }
}