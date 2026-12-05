using Unity.Netcode;
using UnityEngine;

public class HoleLogic : MonoBehaviour
{
    public float fuelLoss = 20f;
    public float spawnMargin = 3f;
    public float hitCooldown = 0.5f;
    public float fallStartHeight = 0f;

    private static float lastHitTime = -10f;
    private static Player1Movement player;
    private Renderer holeRenderer;

    void Awake()
    {
        holeRenderer = GetComponent<Renderer>();
        GetComponent<Collider>().isTrigger = true;
    }

    void Update()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsHost) return;

        if (player == null)
            player = FindFirstObjectByType<Player1Movement>();

        if (player == null || player.isFalling) return;

        Bounds b = holeRenderer.bounds;
        Vector3 p = player.transform.position;

        if (p.x >= b.min.x && p.x <= b.max.x && p.z >= b.min.z && p.z <= b.max.z && p.y < b.max.y + fallStartHeight)
            player.isFalling = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsHost) return;

        Player1Movement movement = other.GetComponentInParent<Player1Movement>();
        if (movement == null) return;

        if (Time.time - lastHitTime < hitCooldown) return;
        lastHitTime = Time.time;

        movement.Respawn(GetRespawnPosition(movement.transform.position));

        Player1Fuel fuel = movement.GetComponent<Player1Fuel>();
        if (fuel != null)
            fuel.LoseFuel(fuelLoss);
    }

    Vector3 GetRespawnPosition(Vector3 playerPosition)
    {
        Bounds b = holeRenderer.bounds;

        Vector3 forward = GetRoadDirection();

        float halfLength = Mathf.Abs(forward.x) * b.extents.x + Mathf.Abs(forward.z) * b.extents.z;
        Vector3 position = b.center + forward * (halfLength + spawnMargin);

        position.x = playerPosition.x;
        position.y = playerPosition.y;

        return position;
    }

    Vector3 GetRoadDirection()
    {
        Transform section = transform;
        NetworkObject sectionObject = GetComponentInParent<NetworkObject>();
        if (sectionObject != null)
            section = sectionObject.transform;

        Transform s = FindDeep(section, "StartPoint");
        Transform e = FindDeep(section, "EndPoint");

        if (s != null && e != null)
        {
            Vector3 direction = e.position - s.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
                return direction.normalized;
        }

        Vector3 fallback = transform.forward;
        fallback.y = 0f;
        return fallback.normalized;
    }

    Transform FindDeep(Transform parent, string name)
    {
        foreach (Transform t in parent.GetComponentsInChildren<Transform>())
            if (t.name == name) return t;
        return null;
    }
}