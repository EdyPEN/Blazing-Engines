using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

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

    private NetworkList<NetworkObjectReference> generatedSectionReferences = new NetworkList<NetworkObjectReference>();
    private List<Transform> generatedSections = new List<Transform>();

    public override void OnNetworkSpawn()
    {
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

        Vector3 endPos = lastEnd.position;
        Quaternion endRot = lastEnd.rotation;

        for (int i = 1; i < totalSections; i++)
        {
            RoadPreset chosen = PickWeighted();
            if (chosen == null || chosen.prefab == null) return;

            GameObject obj = Instantiate(chosen.prefab, transform);
            obj.GetComponent<NetworkObject>().Spawn(true);

            Transform s = FindDeep(obj.transform, "StartPoint");
            Transform e = FindDeep(obj.transform, "EndPoint");

            if (s == null || e == null)
            {
                Debug.LogError(chosen.prefab.name + " needs StartPoint and EndPoint children.", chosen.prefab);
                Destroy(obj);
                return;
            }

            Quaternion delta = endRot * Quaternion.Inverse(s.rotation);
            obj.transform.rotation = delta * obj.transform.rotation;

            Vector3 target = endPos - endRot * Vector3.forward * overlap;
            obj.transform.position += target - s.position;

            endPos = e.position;
            endRot = e.rotation;

            generatedSections.Add(obj.transform);
            generatedSectionReferences.Add(obj.GetComponent<NetworkObject>());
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

    Transform FindDeep(Transform parent, string name)
    {
        foreach (Transform t in parent.GetComponentsInChildren<Transform>())
            if (t.name == name) return t;
        return null;
    }

    RoadPreset PickWeighted()
    {
        float total = 0f;
        foreach (var p in presets) total += p.weight;
        if (total <= 0f)
        {
            Debug.LogWarning("RoadGenerator: all weights are 0. Set Normal to 10 and the others to 1.");
            return null;
        }

        float roll = Random.value * total;
        float sum = 0f;
        foreach (var p in presets)
        {
            sum += p.weight;
            if (roll <= sum) return p;
        }
        return presets[presets.Count - 1];
    }
}