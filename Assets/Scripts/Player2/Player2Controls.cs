using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static ElementsScript;
using static HazardSpawner;

public class Player2Controls : MonoBehaviour
{
    [Header("References")]
    public GameObject player1;

    [Header("Current Selection")]
    public Elements selectedElement;
    public HazardType selectedType;
    public int selectedSection;

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        ChooseElement(keyboard);
        ChooseType(keyboard);
        ChooseSection(keyboard);

        if (keyboard.spaceKey.wasPressedThisFrame)
            PlaceHazard();
    }

    void ChooseElement(Keyboard keyboard)
    {
        if (keyboard.digit1Key.wasPressedThisFrame) selectedElement = Elements.Fire;
        else if (keyboard.digit2Key.wasPressedThisFrame) selectedElement = Elements.Ice;
        else if (keyboard.digit3Key.wasPressedThisFrame) selectedElement = Elements.Lightning;
        else if (keyboard.digit4Key.wasPressedThisFrame) selectedElement = Elements.Chaos;
        else if (keyboard.digit5Key.wasPressedThisFrame) selectedElement = Elements.Ground;
    }

    void ChooseType(Keyboard keyboard)
    {
        if (keyboard.qKey.wasPressedThisFrame) selectedType = HazardType.enemy;
        else if (keyboard.wKey.wasPressedThisFrame) selectedType = HazardType.trap;
    }

    void ChooseSection(Keyboard keyboard)
    {
        if (keyboard.aKey.wasPressedThisFrame) selectedSection = 0;
        else if (keyboard.sKey.wasPressedThisFrame) selectedSection = 1;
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