using UnityEngine;

public class GroundGenerator : MonoBehaviour
{
    public RoadGenerator roadGenerator;
    public float padding = 20f;

    private int builtCount = 0;
    private int firstAlive = 0;
    private int trimmedFor = -1;
    private float backEdge;
    private float frontEdge;

    void Start()
    {
        if (roadGenerator == null)
            roadGenerator = FindFirstObjectByType<RoadGenerator>();

        float halfLength = transform.localScale.z * 5f;
        backEdge = transform.position.z - halfLength;
        frontEdge = transform.position.z + halfLength;
    }

    void Update()
    {
        if (roadGenerator == null) return;

        int total = roadGenerator.GetGeneratedSectionCount();
        bool changed = false;

        while (builtCount < total)
        {
            Transform section = roadGenerator.GetGeneratedSection(builtCount);
            if (section == null) break;

            Transform e = FindDeep(section, "EndPoint");
            if (e != null)
            {
                frontEdge = Mathf.Max(frontEdge, e.position.z + padding);
                changed = true;
            }

            builtCount++;
        }

        while (firstAlive < builtCount && roadGenerator.GetGeneratedSection(firstAlive) == null)
            firstAlive++;

        if (roadGenerator.startSection == null && firstAlive < builtCount && trimmedFor != firstAlive)
        {
            Transform s = FindDeep(roadGenerator.GetGeneratedSection(firstAlive), "StartPoint");
            if (s != null)
            {
                float newBack = s.position.z - padding;
                if (newBack > backEdge && newBack < frontEdge)
                {
                    backEdge = newBack;
                    changed = true;
                }
            }

            trimmedFor = firstAlive;
        }

        if (changed)
            Apply();
    }

    void Apply()
    {
        float length = frontEdge - backEdge;

        Vector3 scale = transform.localScale;
        scale.z = length / 10f;
        transform.localScale = scale;

        Vector3 pos = transform.position;
        pos.z = backEdge + length * 0.5f;
        transform.position = pos;
    }

    Transform FindDeep(Transform parent, string name)
    {
        foreach (Transform t in parent.GetComponentsInChildren<Transform>())
            if (t.name == name) return t;
        return null;
    }
}