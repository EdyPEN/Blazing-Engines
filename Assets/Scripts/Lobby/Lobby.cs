using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Lobby : NetworkBehaviour
{
    public static Lobby Instance;

    public NetworkList<LobbyEntry> Players;
    public NetworkVariable<FixedString64Bytes> Status = new();
    public readonly List<string> Chat = new();

    void Awake()
    {
        Instance = this;
        Players = new NetworkList<LobbyEntry>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            NetworkManager.OnClientDisconnectCallback += OnClientLeft;
        if (IsClient)
            JoinRpc(LobbyHud.PlayerName);
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer)
            NetworkManager.OnClientDisconnectCallback -= OnClientLeft;
    }

    [Rpc(SendTo.Server)]
    void JoinRpc(FixedString32Bytes name, RpcParams p = default)
    {
        ulong who = p.Receive.SenderClientId;
        if (name.Length < 3) name = $"player{who}";
        Players.Add(new LobbyEntry { ClientId = who, Name = name });
        Status.Value = $"{name} joined";
    }

    [Rpc(SendTo.Server)]
    void ReadyRpc(RpcParams p = default)
    {
        int i = IndexOf(p.Receive.SenderClientId);
        if (i < 0) return;
        var row = Players[i];
        row.Ready = !row.Ready;
        Players[i] = row;
    }

    [Rpc(SendTo.Server)]
    void SayRpc(FixedString128Bytes text, RpcParams p = default)
    {
        int i = IndexOf(p.Receive.SenderClientId);
        if (i < 0 || text.Length == 0) return;
        ChatRpc(Players[i].Name, text);
    }

    [Rpc(SendTo.Server)]
    void StartRpc(RpcParams p = default)
    {
        if (p.Receive.SenderClientId != NetworkManager.ServerClientId)
        {
            Status.Value = "only the host can start";
            return;
        }
        if (Players.Count < 2)
        {
            Status.Value = "need two players";
            return;
        }
        foreach (var row in Players)
            if (!row.Ready)
            {
                Status.Value = $"{row.Name} is not ready";
                return;
            }

        NetworkManager.SceneManager
            .LoadScene("MainScene", LoadSceneMode.Single);
    }

    [Rpc(SendTo.Everyone)]
    void ChatRpc(FixedString32Bytes name, FixedString128Bytes text)
    {
        Chat.Add($"{name}: {text}");
    }

    void OnClientLeft(ulong who)
    {
        int i = IndexOf(who);
        if (i >= 0) Players.RemoveAt(i);
    }

    int IndexOf(ulong clientId)
    {
        for (int i = 0; i < Players.Count; i++)
            if (Players[i].ClientId == clientId) return i;
        return -1;
    }

    public void Ready() => ReadyRpc();
    public void Say(string text) => SayRpc(text);
    public void StartGame() => StartRpc();
}