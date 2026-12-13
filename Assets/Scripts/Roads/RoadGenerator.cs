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
    public int initialSections = 10;
    public int sectionsPerBatch = 10;
    public int generateWhenSectionsAheadAtMost = 5;
    public int sectionsToKeepBehind = 2;
    public Transform player1;
    public float heightOffset = 0.1f;
    public float overlap = 0.02f;
    public GameObject checkpointPrefab;
    [Min(1)] public int checkpointInterval = 20;

    private NetworkList<NetworkObjectReference> generatedSectionReferences;
    private List<Transform> generatedSections = new List<Transform>();
    private bool generationComplete = false;

    private List<Transform> sectionStartPoints = new List<Transform>();
    private Vector3 endPos;
    private Quaternion endRot;
    private bool isGenerating = false;
    private bool ready = false;
    private int playerSectionIndex = -1;
    private int nextToDespawn = -1;

    void Awake()
    {
        generatedSectionReferences = new NetworkList<NetworkObjectReference>();
    }

    public override void OnNetworkSpawn()
    {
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

        endPos = lastEnd.position;
        endRot = lastEnd.rotation;
        ready = true;

        StartCoroutine(GenerateRoadSectionsCoroutine(initialSections));
    }

    void Update()
    {
        if (!IsHost || !ready || !generationComplete || isGenerating) return;

        if (player1 == null && NetworkManager.LocalClient != null && NetworkManager.LocalClient.PlayerObject != null)
            player1 = NetworkManager.LocalClient.PlayerObject.transform;

        if (player1 == null) return;

        UpdatePlayerSectionIndex();
        DespawnOldSections();

        int sectionsAhead = sectionStartPoints.Count - 1 - playerSectionIndex;
        if (sectionsAhead <= generateWhenSectionsAheadAtMost)
            StartCoroutine(GenerateRoadSectionsCoroutine(sectionsPerBatch));
    }

    void UpdatePlayerSectionIndex()
    {
        while (playerSectionIndex + 1 < sectionStartPoints.Count)
        {
            Transform next = sectionStartPoints[playerSectionIndex + 1];
            if (Vector3.Dot(player1.position - next.position, next.forward) >= 0f)
            {
                playerSectionIndex++;
                ScoreManager.AddSection();
            }
            else
                break;
        }
    }

    void DespawnOldSections()
    {
        int despawnUpTo = playerSectionIndex - 1 - Mathf.Max(2, sectionsToKeepBehind);

        while (nextToDespawn <= despawnUpTo)
        {
            if (nextToDespawn == -1)
            {
                DespawnObject(startSection);
            }
            else if (nextToDespawn < generatedSectionReferences.Count)
            {
                if (generatedSectionReferences[nextToDespawn].TryGet(out NetworkObject netObj))
                    netObj.Despawn(true);

                if (nextToDespawn < generatedSections.Count)
                    generatedSections[nextToDespawn] = null;
            }

            nextToDespawn++;
        }
    }

    void DespawnObject(Transform target)
    {
        if (target == null) return;

        NetworkObject netObj = target.GetComponent<NetworkObject>();
        if (netObj != null && netObj.IsSpawned)
            netObj.Despawn(true);
        else
            Destroy(target.gameObject);
    }

    IEnumerator GenerateRoadSectionsCoroutine(int amount)
    {
        isGenerating = true;

        for (int i = 0; i < amount; i++)
        {
            int sectionNumber = generatedSectionReferences.Count + 2;
            bool isCheckpointSection =
                checkpointInterval > 0 && sectionNumber % checkpointInterval == 0;

            GameObject sectionPrefab;

            if (isCheckpointSection)
            {
                sectionPrefab = checkpointPrefab;
            }
            else
            {
                RoadPreset chosen = PickWeighted();
                sectionPrefab = chosen != null ? chosen.prefab : null;
            }

            if (sectionPrefab == null)
            {
                Debug.LogError(
                    isCheckpointSection
                        ? "RoadGenerator: Checkpoint prefab is not assigned."
                        : "RoadGenerator: Failed to pick a road preset.");
                isGenerating = false;
                yield break;
            }

            GameObject obj = Instantiate(sectionPrefab, transform);
            NetworkObject netObj = obj.GetComponent<NetworkObject>();

            if (netObj == null)
            {
                Debug.LogError("RoadGenerator: Road prefab missing NetworkObject component.", sectionPrefab);
                Destroy(obj);
                isGenerating = false;
                yield break;
            }

            Transform s = FindDeep(obj.transform, "StartPoint");
            Transform e = FindDeep(obj.transform, "EndPoint");

            if (s == null || e == null)
            {
                Debug.LogError(sectionPrefab.name + " needs StartPoint and EndPoint children.", sectionPrefab);
                Destroy(obj);
                isGenerating = false;
                yield break;
            }

            Quaternion delta = endRot * Quaternion.Inverse(s.rotation);
            obj.transform.rotation = delta * obj.transform.rotation;

            Vector3 target = endPos - endRot * Vector3.forward * overlap;
            obj.transform.position += target - s.position;

            endPos = e.position;
            endRot = e.rotation;

            netObj.Spawn(false);

            generatedSectionReferences.Add(netObj);
            generatedSections.Add(obj.transform);
            sectionStartPoints.Add(s);

            yield return new WaitForSeconds(0.01f);
        }

        isGenerating = false;
        generationComplete = true;
        //Debug.Log("RoadGenerator: Road generation batch complete. Total sections: " + generatedSectionReferences.Count);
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
                generatedSections.Add(netObj.transform);
            else
                generatedSections.Add(null);
        }
    }

    public Transform GetGeneratedSection(int index)
    {
        if (index >= 0 && index < generatedSections.Count && generatedSections[index] != null)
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

    public int GetPlayerSectionIndex()
    {
        return playerSectionIndex;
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