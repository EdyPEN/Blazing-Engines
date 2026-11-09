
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

    [Header("Lane Offsets (trap only, world X)")]
    public float chaosLaneOffset = -1.5f;
    public float lightningLaneOffset = 1.5f;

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

        Vector3 position = spawnPoint.position;

        if (hazardType == HazardType.trap)
        {
            position += GetLaneOffset(element);
        }

        GameObject hazardObj = Instantiate(
            prefab,
            position,
            prefab.transform.rotation
        );

        if (hazardObj.TryGetComponent<HazardBase>(out HazardBase hazardBase))
            hazardBase.Initialize(hazardType, player);

        if (networked)
        {
            if (hazardObj.TryGetComponent<NetworkObject>(out NetworkObject netObj))
            {
                netObj.Spawn();
            }
            else
            {
                Debug.LogError("Hazard prefab is missing a NetworkObject!");
            }
        }

        occupied = true;
        return true;
    }

    Vector3 GetLaneOffset(Elements element)
    {
        if (element == Elements.Chaos)
            return Vector3.right * chaosLaneOffset;

        if (element == Elements.Lightning)
            return Vector3.right * lightningLaneOffset;

        return Vector3.zero;
    }
}