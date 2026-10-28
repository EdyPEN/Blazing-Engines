using UnityEngine;
using UnityEngine.InputSystem;

public class EnemySpawner : MonoBehaviour
{
    public enum HazardType { trap, enemy };
    public HazardType type;
    public HazardData[] elementHazard;
    public int currentElementIndex = 0;
    public Transform spawnPoint;

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            SpawnHazardOfCurrentElement();
        }
    }

    void SpawnHazardOfCurrentElement()
    {
        if (elementHazard.Length == 0 || elementHazard[currentElementIndex] == null) return;

        HazardData activeData = elementHazard[currentElementIndex];
        GameObject hazardObj = null;

        if (type == HazardType.trap)
            hazardObj = Instantiate(activeData.trapPrefab, spawnPoint.position, Quaternion.identity);
        else
            hazardObj = Instantiate(activeData.enemyPrefab, spawnPoint.position, Quaternion.identity);

        if (hazardObj.TryGetComponent<HazardBase>(out HazardBase hazardBase))
            hazardBase.Initialize(activeData, type);
    }
}
