using Unity.Netcode;
using TMPro;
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
    public TMP_Text messageText;
    public float messageDuration = 2f;
    float messageTimer;

    [Header("UI Highlights")]
    public GameObject[] elementHighlights;
    public GameObject[] typeHighlights;
    public GameObject[] sectionHighlights;

    void Start()
    {
        if (IsHost)
            player2Canvas.enabled = false;
        else
            player2Canvas.enabled = true;
    }

    void Update()
    {
        if (IsHost) return;

        UpdateMessage();

        if (ScoreManager.Instance != null && ScoreManager.Instance.GameOver.Value) return;

        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening)
            return;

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

    public void ChooseElement(int elementNumber)
    {
        if (elementNumber < 1 || elementNumber > 5) return;

        if (IsServer && IsSpawned)
        {
            ChooseElementOnClientsRpc(elementNumber);
            return;
        }

        ApplyElementSelection(elementNumber);
    }

    [Rpc(SendTo.NotServer)]
    void ChooseElementOnClientsRpc(int elementNumber)
    {
        ApplyElementSelection(elementNumber);
    }

    void ApplyElementSelection(int elementNumber)
    {
        switch (elementNumber)
        {
            case 1:
                selectedElement = Elements.Fire;
                SetHighlight(elementHighlights, 0);
                break;

            case 2:
                selectedElement = Elements.Ice;
                SetHighlight(elementHighlights, 1);
                break;

            case 3:
                selectedElement = Elements.Lightning;
                SetHighlight(elementHighlights, 2);
                break;

            case 4:
                selectedElement = Elements.Chaos;
                SetHighlight(elementHighlights, 3);
                break;

            case 5:
                selectedElement = Elements.Ground;
                SetHighlight(elementHighlights, 4);
                break;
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

    public void ChooseType(int typeNumber)
    {
        if (typeNumber < 1 || typeNumber > 2) return;

        if (IsServer && IsSpawned)
        {
            ChooseTypeOnClientsRpc(typeNumber);
            return;
        }

        ApplyTypeSelection(typeNumber);
    }

    [Rpc(SendTo.NotServer)]
    void ChooseTypeOnClientsRpc(int typeNumber)
    {
        ApplyTypeSelection(typeNumber);
    }

    void ApplyTypeSelection(int typeNumber)
    {
        switch (typeNumber)
        {
            case 1:
                selectedType = HazardType.trap;
                SetHighlight(typeHighlights, 1);
                break;

            case 2:
                selectedType = HazardType.enemy;
                SetHighlight(typeHighlights, 0);
                break;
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

    public void ChooseSection(int sectionNumber)
    {
        if (sectionNumber != 1 && sectionNumber != 2) return;

        if (IsServer && IsSpawned)
        {
            ChooseSectionOnClientsRpc(sectionNumber);
            return;
        }

        ApplySectionSelection(sectionNumber);
    }

    [Rpc(SendTo.NotServer)]
    void ChooseSectionOnClientsRpc(int sectionNumber)
    {
        ApplySectionSelection(sectionNumber);
    }

    void ApplySectionSelection(int sectionNumber)
    {
        selectedSection = sectionNumber == 1 ? 0 : 1;
        SetHighlight(sectionHighlights, selectedSection);
    }

    void PlaceHazard()
    {
        PlaceHazardServerRpc(selectedType, selectedElement, selectedSection);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    void PlaceHazardServerRpc(HazardType hazardType, Elements element, int section)
    {
        GameObject p1 = GetPlayer1();
        if (p1 == null) return;

        if (hazardType == HazardType.enemy && element != Elements.Ground && EnemyAlive(element))
        {
            ShowMessageRpc(element);
            return;
        }

        HazardSpawner spawner = GetSectionSpawner(section, p1);
        if (spawner == null) return;

        if (!spawner.TrySpawn(hazardType, element, p1))
        {
            Debug.Log("Section " + (section + 1) + " already has a hazard");
            return;
        }

        ScoreManager.AddHazardSent();

        //Debug.Log("Placed " + element + " " + hazardType + " in section " + (section + 1));
    }

    bool EnemyAlive(Elements element)
    {
        foreach (HazardBase hazard in FindObjectsByType<HazardBase>(FindObjectsSortMode.None))
        {
            if (hazard.IsEnemy && hazard.data != null && hazard.data.elementName == element && hazard.NetworkObject.IsSpawned)
                return true;
        }

        return false;
    }

    [Rpc(SendTo.NotServer)]
    void ShowMessageRpc(Elements element)
    {
        if (messageText == null) return;

        messageText.text = "Can't deploy the " + element.ToString() + " Enemy now";
        messageText.gameObject.SetActive(true);
        messageTimer = messageDuration;
    }

    void UpdateMessage()
    {
        if (messageTimer <= 0f) return;

        messageTimer -= Time.deltaTime;

        if (messageTimer <= 0f && messageText != null)
            messageText.gameObject.SetActive(false);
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
        if (road == null) return null;

        System.Collections.Generic.List<Transform> sections = new System.Collections.Generic.List<Transform>();
        if (road.startSection != null)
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