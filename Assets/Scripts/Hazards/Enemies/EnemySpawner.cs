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

        if (type  == HazardType.trap)
        {
            GameObject trapObj = Instantiate(activeData.trapPrefab, spawnPoint.position, Quaternion.identity);

            if (trapObj.TryGetComponent<HazardBase>(out HazardBase trapBase))
                trapBase.Initialize(activeData);
        }
        else
        {
            GameObject enemyObj = Instantiate(activeData.enemyPrefab, spawnPoint.position, Quaternion.identity);

            if (enemyObj.TryGetComponent<HazardBase>(out HazardBase enemyBase))
                enemyBase.Initialize(activeData);
        }
    }
}
