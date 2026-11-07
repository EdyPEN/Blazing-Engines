using System.Collections.Generic;
using UnityEngine;

public class Player2Camera : MonoBehaviour
{
    public Transform player1;
    public RoadGenerator roadGenerator;
    public float moveSpeed = 4f;

    readonly List<Bounds> sectionBounds = new List<Bounds>();
    int cachedChildCount = -1;
    int currentIndex;
    bool initialized;
    Vector3 offset;

    void LateUpdate()
    {
        if (!player1 || !roadGenerator) return;

        RebuildBoundsIfNeeded();
        if (sectionBounds.Count == 0) return;

        if (!initialized)
        {
            Vector3 c = sectionBounds[0].center;
            offset = transform.position - new Vector3(c.x, 0f, c.z);
            currentIndex = 0;
            initialized = true;
        }

        currentIndex = Mathf.Max(currentIndex, GetNearestSectionIndex());

        Vector3 center = sectionBounds[currentIndex].center;
        Vector3 target = new Vector3(center.x + offset.x, transform.position.y, center.z + offset.z);

        transform.position = Vector3.Lerp(transform.position, target, moveSpeed * Time.deltaTime);
    }

    int GetNearestSectionIndex()
    {
        int best = 0;
        float bestDist = float.MaxValue;
        Vector3 p = player1.position;
        p.y = 0f;

        for (int i = 0; i < sectionBounds.Count; i++)
        {
            Vector3 c = sectionBounds[i].center;
            c.y = 0f;
            float d = (c - p).sqrMagnitude;
            if (d < bestDist)
            {
                bestDist = d;
                best = i;
            }
        }
        return best;
    }

    void RebuildBoundsIfNeeded()
    {
        int count = roadGenerator.GetGeneratedSectionCount();
        if (count == cachedChildCount) return;
        cachedChildCount = count;
        sectionBounds.Clear();

        if (roadGenerator.startSection != null)
            sectionBounds.Add(GetBounds(roadGenerator.startSection));

        for (int i = 0; i < roadGenerator.GetGeneratedSectionCount(); i++)
        {
            Transform section = roadGenerator.GetGeneratedSection(i);
            if (section != null)
                sectionBounds.Add(GetBounds(section));
        }
    }

    Bounds GetBounds(Transform section)
    {
        Renderer[] rs = section.GetComponentsInChildren<Renderer>();
        Bounds b = rs.Length > 0 ? rs[0].bounds : new Bounds(section.position, Vector3.one);
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        return b;
    }
}