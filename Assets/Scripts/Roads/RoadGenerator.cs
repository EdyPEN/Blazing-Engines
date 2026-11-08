using Unity.Netcode;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RoadPreset
{
    public GameObject prefab;
    [Min(0f)] public float weight = 1f;
}

public class RoadGenerator : NetworkBehaviour
{
    public List<RoadPreset> presets = new List<RoadPreset>();
    public Transform startSection;
    public int totalSections = 20;
    public float heightOffset = 0.1f;
    public float overlap = 0.02f;

    private NetworkList<NetworkObjectReference> generatedSectionReferences;
    private List<Transform> generatedSections = new List<Transform>();
    private bool generationComplete = false;

    void Awake()
    {
        generatedSectionReferences = new NetworkList<NetworkObjectReference>();
    }

    public override void OnNetworkSpawn()
    {
        // All clients subscribe to the NetworkList changes
        generatedSectionReferences.OnListChanged += OnSectionListChanged;
        RebuildLocalCache();

        if (!IsHost) return;

        if (startSection == null)
        {
            Debug.LogError("RoadGenerator: drag NormalRoadSection into Start Section.");
            return;
        }

        startSection.position += Vector3.up * heightOffset;

        Transform lastEnd = FindDeep(startSection, "EndPoint");
        if (lastEnd == null)
        {
            Debug.LogError("RoadGenerator: the start section has no EndPoint child.", startSection);
            return;
        }

        // Start coroutine to generate sections with small delays between each spawn
        StartCoroutine(GenerateRoadSectionsCoroutine(lastEnd));
    }

    IEnumerator GenerateRoadSectionsCoroutine(Transform lastEnd)
    {
        Vector3 endPos = lastEnd.position;
        Quaternion endRot = lastEnd.rotation;

        for (int i = 1; i < totalSections; i++)
        {
            RoadPreset chosen = PickWeighted();
            if (chosen == null || chosen.prefab == null)
            {
                Debug.LogError("RoadGenerator: Failed to pick a road preset.");
                yield break;
            }

            GameObject obj = Instantiate(chosen.prefab, transform);
            NetworkObject netObj = obj.GetComponent<NetworkObject>();
            
            if (netObj == null)
            {
                Debug.LogError("RoadGenerator: Road prefab missing NetworkObject component.", chosen.prefab);
                Destroy(obj);
                yield break;
            }

            Transform s = FindDeep(obj.transform, "StartPoint");
            Transform e = FindDeep(obj.transform, "EndPoint");

            if (s == null || e == null)
            {
                Debug.LogError(chosen.prefab.name + " needs StartPoint and EndPoint children.", chosen.prefab);
                Destroy(obj);
                yield break;
            }

            Quaternion delta = endRot * Quaternion.Inverse(s.rotation);
            obj.transform.rotation = delta * obj.transform.rotation;

            Vector3 target = endPos - endRot * Vector3.forward * overlap;
            obj.transform.position += target - s.position;

            endPos = e.position;
            endRot = e.rotation;

            // Spawn the network object - this sends spawn message to all clients
            netObj.Spawn(false);
            
            // Add to NetworkList after spawning
            generatedSectionReferences.Add(netObj);
            generatedSections.Add(obj.transform);

            // Small delay to allow network messages to propagate before next spawn
            yield return new WaitForSeconds(0.01f);
        }

        generationComplete = true;
        Debug.Log("RoadGenerator: Road generation complete. Total sections: " + generatedSectionReferences.Count);
    }

    public override void OnNetworkDespawn()
    {
        generatedSectionReferences.OnListChanged -= OnSectionListChanged;
    }

    void OnSectionListChanged(NetworkListEvent<NetworkObjectReference> changeEvent)
    {
        RebuildLocalCache();
    }

    void RebuildLocalCache()
    {
        generatedSections.Clear();
        foreach (var netObjRef in generatedSectionReferences)
        {
            if (netObjRef.TryGet(out NetworkObject netObj))
            {
                generatedSections.Add(netObj.transform);
            }
        }
    }

    public Transform GetGeneratedSection(int index)
    {
        if (index >= 0 && index < generatedSections.Count)
            return generatedSections[index];

        if (index >= 0 && index < generatedSectionReferences.Count)
        {
            if (generatedSectionReferences[index].TryGet(out NetworkObject netObj))
                return netObj.transform;
        }

        return null;
    }

    public int GetGeneratedSectionCount()
    {
        return Mathf.Max(generatedSections.Count, generatedSectionReferences.Count);
    }

    public bool IsGenerationComplete()
    {
        return generationComplete;
    }

    Transform FindDeep(Transform parent, string name)
    {
        foreach (Transform t in parent.GetComponentsInChildren<Transform>())
            if (t.name == name) return t;
        return null;
    }

    RoadPreset PickWeighted()
    {
        if (presets.Count == 0) return null;

        float totalWeight = 0;
        foreach (var preset in presets)
            totalWeight += preset.weight;

        if (totalWeight <= 0) return presets[0];

        float randomValue = Random.value * totalWeight;
        foreach (var preset in presets)
        {
            randomValue -= preset.weight;
            if (randomValue <= 0)
                return preset;
        }

        return presets[presets.Count - 1];
    }
}