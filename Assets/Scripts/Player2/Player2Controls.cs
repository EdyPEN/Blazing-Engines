using System.Collections.Generic;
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

    HazardSpawner GetSectionSpawner(int section)
    {
        HazardSpawner[] allSpawners = FindObjectsByType<HazardSpawner>(FindObjectsSortMode.None);
        List<HazardSpawner> spawnersAhead = new List<HazardSpawner>();

        foreach (HazardSpawner spawner in allSpawners)
        {
            if (spawner.transform.position.z > player1.transform.position.z)
                spawnersAhead.Add(spawner);
        }

        spawnersAhead.Sort((a, b) => a.transform.position.z.CompareTo(b.transform.position.z));

        if (section >= spawnersAhead.Count) return null;
        return spawnersAhead[section];
    }

    void PlaceHazard()
    {
        HazardSpawner spawner = GetSectionSpawner(selectedSection);
        if (spawner == null) return;

        spawner.player1 = player1;
        spawner.type = selectedType;
        spawner.currentElement = selectedElement;
        spawner.spawn = true;

        Debug.Log("Placed " + selectedElement + " " + selectedType + " in section " + (selectedSection + 1));
    }
}