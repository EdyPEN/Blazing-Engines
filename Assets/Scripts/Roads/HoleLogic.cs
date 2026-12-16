using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class HoleLogic : MonoBehaviour
{
    public float fuelLoss = 20f;
    public float spawnMargin = 3f;
    public float heightAbove = 1.5f;
    public float entryDelay = 2.3f;
    public float sideInset = 1f;
    public float maxFallTime = 3f;
    public float hitCooldown = 0.5f;

    private static float lastRespawnTime = -10f;
    private static Player1Movement player;
    private Renderer holeRenderer;

    [SerializeField] private AudioSource fallAudioSource;
    [SerializeField] private AudioClip fallClip;

    void Awake()
    {
        holeRenderer = GetComponent<Renderer>();
        GetComponent<Collider>().isTrigger = true;
    }

    void Update()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsHost) return;
        if (Player1Fuel.isDead.Value) return;

        if (player == null)
            player = FindFirstObjectByType<Player1Movement>();

        if (player == null || player.isFalling) return;

        Bounds b = holeRenderer.bounds;
        Vector3 p = player.transform.position;
        float side = Mathf.Min(sideInset, b.extents.x * 0.9f);

        bool overHole = p.x >= b.min.x + side && p.x <= b.max.x - side && p.z >= b.min.z + entryDelay && p.z <= b.max.z;
        bool atHoleHeight = p.y <= b.max.y + heightAbove && p.y >= b.max.y - 3f;

        if (overHole && atHoleHeight)
        {
            player.isFalling = true;

            if (fallAudioSource != null && fallClip != null)
                fallAudioSource.PlayOneShot(fallClip);

            player.StartCoroutine(WatchFall(player, GetRespawnPosition(p)));
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsHost) return;
        if (Player1Fuel.isDead.Value) return;

        Player1Movement movement = other.GetComponentInParent<Player1Movement>();
        if (movement == null) return;

        RespawnPlayer(movement, GetRespawnPosition(movement.transform.position));
    }

    IEnumerator WatchFall(Player1Movement movement, Vector3 respawnPosition)
    {
        float elapsed = 0f;

        while (movement.isFalling && elapsed < maxFallTime)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (!movement.isFalling) yield break;

        if (Player1Fuel.isDead.Value)
        {
            movement.isFalling = false;
            yield break;
        }

        RespawnPlayer(movement, respawnPosition);
    }

    void RespawnPlayer(Player1Movement movement, Vector3 respawnPosition)
    {
        if (Time.time - lastRespawnTime < hitCooldown) return;
        lastRespawnTime = Time.time;

        Player1Fuel fuel = movement.GetComponent<Player1Fuel>();
        bool fatal = fuel != null && fuel.CurrentFuel <= fuelLoss;

        movement.Respawn(respawnPosition, !fatal);

        if (fuel != null)
        {
            fuel.LoseFuel(fuelLoss);
            ScoreManager.AddHoleFall();
        }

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