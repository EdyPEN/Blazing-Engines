using Unity.Netcode;
using TMPro;
using UnityEngine;

public class ScoreManager : NetworkBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public NetworkVariable<int> Score = new NetworkVariable<int>(0);
    public NetworkVariable<int> HazardsDestroyed = new NetworkVariable<int>(0);
    public NetworkVariable<int> HazardsSent = new NetworkVariable<int>(0);
    public NetworkVariable<float> FinalTime = new NetworkVariable<float>(0f);
    public NetworkVariable<bool> GameOver = new NetworkVariable<bool>(false);

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private int sectionPoints = 1;
    [SerializeField] private int checkpointPoints = 5;
    [SerializeField] private int rampPoints = 2;
    [SerializeField] private int holePenalty = -2;
    [SerializeField] private int hazardPoints = 2;

    private int lastCheckpointSection = -1;
    private float startTime;

    public override void OnNetworkSpawn()
    {
        Instance = this;
        Score.OnValueChanged += OnScoreChanged;
        UpdateText(Score.Value);

        if (IsServer)
        {
            startTime = Time.time;
            NetworkManager.OnClientDisconnectCallback += OnClientDisconnected;
        }
    }

    public override void OnNetworkDespawn()
    {
        Score.OnValueChanged -= OnScoreChanged;
        if (Instance == this) Instance = null;

        if (IsServer && NetworkManager != null)
            NetworkManager.OnClientDisconnectCallback -= OnClientDisconnected;
    }

    void OnClientDisconnected(ulong clientId)
    {
        if (clientId == NetworkManager.ServerClientId || GameOver.Value) return;

        StopPlayer1();
        EndGame();
    }

    void OnScoreChanged(int previousValue, int newValue)
    {
        UpdateText(newValue);
    }

    void UpdateText(int value)
    {
        if (scoreText != null)
            scoreText.text = "Score: " + value;
    }

    void Add(int points)
    {
        if (!IsServer || Player1Fuel.isDead.Value) return;

        Score.Value = Mathf.Max(0, Score.Value + points);
    }

    public static void AddSection()
    {
        if (Instance != null)
            Instance.Add(Instance.sectionPoints);
    }

    public static void AddCheckpoint()
    {
        if (Instance == null) return;

        RoadGenerator road = FindFirstObjectByType<RoadGenerator>();
        int section = road != null ? road.GetPlayerSectionIndex() : -1;

        if (section >= 0 && section == Instance.lastCheckpointSection) return;
        Instance.lastCheckpointSection = section;

        Instance.Add(Instance.checkpointPoints);
    }

    public static void AddRamp()
    {
        if (Instance != null)
            Instance.Add(Instance.rampPoints);
    }

    public static void AddHoleFall()
    {
        if (Instance != null)
            Instance.Add(Instance.holePenalty);
    }

    public static void AddHazard()
    {
        if (Instance == null) return;

        Instance.Add(Instance.hazardPoints);

        if (Instance.IsServer && !Instance.GameOver.Value)
            Instance.HazardsDestroyed.Value++;
    }

    public static void AddHazardSent()
    {
        if (Instance == null || !Instance.IsServer || Instance.GameOver.Value) return;

        Instance.HazardsSent.Value++;
    }

    public static void EndGame()
    {
        if (Instance == null || !Instance.IsServer || Instance.GameOver.Value) return;

        Instance.FinalTime.Value = Time.time - Instance.startTime;
        Instance.GameOver.Value = true;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    void LeaveMatchRpc()
    {
        StopPlayer1();
        EndGame();
    }

    public static void LeaveMatch()
    {
        if (Instance == null) return;

        if (Instance.IsServer)
        {
            StopPlayer1();
            EndGame();
        }
        else
            Instance.LeaveMatchRpc();
    }

    static void StopPlayer1()
    {
        Player1Fuel fuel = FindFirstObjectByType<Player1Fuel>();
        if (fuel != null)
            fuel.StopForLeave();
    }
}