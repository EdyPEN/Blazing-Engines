using UnityEngine;
using UnityEngine.InputSystem;

public class HazardSpawner : MonoBehaviour
{
    public enum HazardType { trap, enemy };
    public HazardType type;
    public HazardData[] elementHazardData;
    public int currentElementIndex = 0;
    public Transform spawnPoint;

    [Header("Testing")] public bool spawn;

    void Update()
    {
        if (spawn)
        {
            SpawnHazardOfCurrentElement();
            spawn = false;
        }
    }

    void SpawnHazardOfCurrentElement()
    {
        currentElementIndex = Mathf.Clamp(currentElementIndex, 0, elementHazardData.Length - 1);

        if (elementHazardData.Length == 0 || elementHazardData[currentElementIndex] == null) return;

        HazardData activeData = elementHazardData[currentElementIndex];
        GameObject hazardObj = null;

        if (type == HazardType.trap)
            hazardObj = Instantiate(activeData.trapPrefab, spawnPoint.position, Quaternion.identity);
        else
            hazardObj = Instantiate(activeData.enemyPrefab, spawnPoint.position, Quaternion.identity);

        if (hazardObj.TryGetComponent<HazardBase>(out HazardBase hazardBase))
            hazardBase.Initialize(type);
    }
}
