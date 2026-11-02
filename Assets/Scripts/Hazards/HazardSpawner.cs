using UnityEngine;
using static ElementsScript;

public class HazardSpawner : MonoBehaviour
{
    public enum HazardType { trap, enemy };
    public HazardType type;
    public HazardData[] elementHazardData;
    public Elements currentElement;
    public Transform spawnPoint;
    public GameObject player1;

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
        if (elementHazardData.Length == 0 || elementHazardData[((int)currentElement)] == null) return;

        HazardData activeData = elementHazardData[((int)currentElement)];
        GameObject hazardObj = null;

        if (type == HazardType.trap)
            hazardObj = Instantiate(activeData.trapPrefab, spawnPoint.position, Quaternion.identity);
        else
            hazardObj = Instantiate(activeData.enemyPrefab, spawnPoint.position, Quaternion.identity);

        if (hazardObj.TryGetComponent<HazardBase>(out HazardBase hazardBase))
            hazardBase.Initialize(type, player1);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            player1 = other.gameObject;
    }
}
