using System.Collections.Generic;
using UnityEngine;

public class Player2Camera : MonoBehaviour
{
    public Transform player1;
    public RoadGenerator roadGenerator;
    public float moveSpeed = 6f;

    readonly List<Bounds> sectionBounds = new List<Bounds>();
    int currentIndex;
    bool initialized;
    Vector3 offset;

    void LateUpdate()
    {
        if (!player1 || !roadGenerator) return;
        if (Player1Fuel.isDead.Value) return;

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
        int best = currentIndex;
        float bestDist = SqrDistanceToPlayer(best);

        while (best + 1 < sectionBounds.Count)
        {
            float d = SqrDistanceToPlayer(best + 1);
            if (d >= bestDist) break;
            bestDist = d;
            best++;
        }
        return best;
    }

    float SqrDistanceToPlayer(int index)
    {
        Vector3 p = player1.position;
        p.y = 0f;
        Vector3 c = sectionBounds[index].center;
        c.y = 0f;
        return (c - p).sqrMagnitude;
    }

    void RebuildBoundsIfNeeded()
    {
        if (sectionBounds.Count == 0)
        {
            if (roadGenerator.startSection == null) return;
            sectionBounds.Add(GetBounds(roadGenerator.startSection));
        }

        int count = roadGenerator.GetGeneratedSectionCount();

        while (sectionBounds.Count - 1 < count)
        {
            Transform section = roadGenerator.GetGeneratedSection(sectionBounds.Count - 1);
            if (section == null) break;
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