using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using static ElementsScript;
using static HazardSpawner;

public class Player2Controls : NetworkBehaviour
{
    [Header("References")]
    public GameObject player1;

    [Header("Current Selection")]
    public Elements selectedElement;
    public HazardType selectedType;
    public int selectedSection;

    [Header("UI")]
    public Canvas player2Canvas;

    [Header("UI Highlights")]
    public GameObject[] elementHighlights;
    public GameObject[] typeHighlights;
    public GameObject[] sectionHighlights;

    bool isPlayer2;

    void Start()
    {
        player2Canvas.enabled = false;

        SetHighlight(elementHighlights, -1);
        SetHighlight(typeHighlights, -1);
        SetHighlight(sectionHighlights, -1);
    }

    void Update()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening)
            return;

        isPlayer2 = NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsHost;

        player2Canvas.enabled = isPlayer2;
        if (!isPlayer2) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        ChooseElement(keyboard);
        ChooseType(keyboard);
        ChooseSection(keyboard);

        if (keyboard.spaceKey.wasPressedThisFrame)
            PlaceHazard();
    }

    void SetHighlight(GameObject[] highlights, int index)
    {
        for (int i = 0; i < highlights.Length; i++)
        {
            if (highlights[i] != null)
                highlights[i].SetActive(i == index);
        }
    }

    void ChooseElement(Keyboard keyboard)
    {
        if (keyboard.digit1Key.wasPressedThisFrame)
        {
            selectedElement = Elements.Fire;
            SetHighlight(elementHighlights, 0);
        }
        else if (keyboard.digit2Key.wasPressedThisFrame)
        {
            selectedElement = Elements.Ice;
            SetHighlight(elementHighlights, 1);
        }
        else if (keyboard.digit3Key.wasPressedThisFrame)
        {
            selectedElement = Elements.Lightning;
            SetHighlight(elementHighlights, 2);
        }
        else if (keyboard.digit4Key.wasPressedThisFrame)
        {
            selectedElement = Elements.Chaos;
            SetHighlight(elementHighlights, 3);
        }
        else if (keyboard.digit5Key.wasPressedThisFrame)
        {
            selectedElement = Elements.Ground;
            SetHighlight(elementHighlights, 4);
        }
    }

    void ChooseType(Keyboard keyboard)
    {
        if (keyboard.qKey.wasPressedThisFrame)
        {
            selectedType = HazardType.enemy;
            SetHighlight(typeHighlights, 0);
        }
        else if (keyboard.wKey.wasPressedThisFrame)
        {
            selectedType = HazardType.trap;
            SetHighlight(typeHighlights, 1);
        }
    }

    void ChooseSection(Keyboard keyboard)
    {
        if (keyboard.aKey.wasPressedThisFrame)
        {
            selectedSection = 0;
            SetHighlight(sectionHighlights, 0);
        }
        else if (keyboard.sKey.wasPressedThisFrame)
        {
            selectedSection = 1;
            SetHighlight(sectionHighlights, 1);
        }
    }

    void PlaceHazard()
    {
        PlaceHazardServerRpc(selectedType, selectedElement, selectedSection);
    }

    [ServerRpc(RequireOwnership = false)]
    void PlaceHazardServerRpc(HazardType hazardType, Elements element, int section)
    {
        GameObject p1 = GetPlayer1();
        if (p1 == null) return;

        HazardSpawner spawner = GetSectionSpawner(section, p1);
        if (spawner == null) return;

        if (!spawner.TrySpawn(hazardType, element, p1))
        {
            Debug.Log("Section " + (section + 1) + " already has a hazard");
            return;
        }

        Debug.Log("Placed " + element + " " + hazardType + " in section " + (section + 1));
    }

    GameObject GetPlayer1()
    {
        if (player1 != null) return player1;

        Player1Movement movement = FindFirstObjectByType<Player1Movement>();
        return movement != null ? movement.gameObject : null;
    }

    HazardSpawner GetSectionSpawner(int section, GameObject p1)
    {
        RoadGenerator road = FindFirstObjectByType<RoadGenerator>();
        if (road == null || road.startSection == null) return null;

        System.Collections.Generic.List<Transform> sections = new System.Collections.Generic.List<Transform>();
        sections.Add(road.startSection);

        int count = road.GetGeneratedSectionCount();
        for (int i = 0; i < count; i++)
        {
            Transform s = road.GetGeneratedSection(i);
            if (s != null) sections.Add(s);
        }

        int current = 0;
        for (int i = 0; i < sections.Count; i++)
        {
            Transform start = FindChildByName(sections[i], "StartPoint");
            if (start == null) continue;

            Vector3 toPlayer = p1.transform.position - start.position;
            if (Vector3.Dot(toPlayer, start.forward) >= 0f)
                current = i;
            else
                break;
        }

        int target = current + 1 + section;
        if (target >= sections.Count) return null;

        return sections[target].GetComponentInChildren<HazardSpawner>();
    }

    Transform FindChildByName(Transform parent, string childName)
    {
        foreach (Transform t in parent.GetComponentsInChildren<Transform>())
            if (t.name == childName) return t;
        return null;
    }
}