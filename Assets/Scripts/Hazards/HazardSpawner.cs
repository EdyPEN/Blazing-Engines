using Unity.Netcode;
using UnityEngine;
using static ElementsScript;

public class HazardSpawner : MonoBehaviour
{
    public enum HazardType { trap, enemy };

    public HazardType type;
    public HazardData[] elementHazardData;
    public Elements currentElement;
    public Transform spawnPoint;
    public GameObject player1;

    [Header("State")]
    public bool occupied;

    [Header("Testing")]
    public bool spawn;

    void Update()
    {
        if (spawn)
        {
            TrySpawn(type, currentElement, player1);
            spawn = false;
        }
    }

    public bool TrySpawn(HazardType hazardType, Elements element, GameObject player)
    {
        if (occupied) return false;

        bool networked = NetworkManager.Singleton != null &&
                         NetworkManager.Singleton.IsListening;

        if (networked && !NetworkManager.Singleton.IsServer)
            return false;

        int index = (int)element;

        if (elementHazardData == null ||
            index >= elementHazardData.Length ||
            elementHazardData[index] == null)
            return false;

        HazardData activeData = elementHazardData[index];

        GameObject prefab = hazardType == HazardType.trap
            ? activeData.trapPrefab
            : activeData.enemyPrefab;

        if (prefab == null) return false;

        if (networked && !prefab.TryGetComponent<NetworkObject>(out _))
        {
            Debug.LogError("Prefab '" + prefab.name + "' has no NetworkObject on its root object.");
            return false;
        }

        Vector3 position = spawnPoint.position + prefab.transform.position;

        //if (hazardType == HazardType.trap && (element == Elements.Ground || element == Elements.Ice))
        //{
        //    position.y = 0.145f;
        //}

        GameObject hazardObj = Instantiate(
            prefab,
            position,
            prefab.transform.rotation
        );

        if (hazardObj.TryGetComponent<HazardBase>(out HazardBase hazardBase))
            hazardBase.Initialize(hazardType, player);
        else if (hazardObj.TryGetComponent<EnemyParent>(out EnemyParent enemyParent))
            enemyParent.Initialize(hazardType, player);

        if (networked)
            hazardObj.GetComponent<NetworkObject>().Spawn();

        occupied = true;
        return true;
    }
}