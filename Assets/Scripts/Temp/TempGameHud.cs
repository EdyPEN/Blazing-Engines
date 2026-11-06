using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

// The lobby panel: connect, then the room. Nothing here decides anything;
// every button asks the Lobby object, and the panel draws what the
// server's list and status say.
public class TempGameHud : MonoBehaviour
{
    public static string PlayerName = "ana";
    const ushort Port = 7777;
    string address = "127.0.0.1", line = "";

    void Start()
    {
        //MazeGame.LobbyScene = gameObject.scene.name;   // where to come back
    }

    void OnGUI()
    {
        var net = NetworkManager.Singleton;
        GUILayout.BeginArea(new Rect(20, 20, 360, 520), GUI.skin.box);
        if (!net.IsListening) DrawConnect(net);
        else if (Lobby.Instance == null || !Lobby.Instance.IsSpawned)
            GUILayout.Label("connecting...");
        else DrawRoom(net, Lobby.Instance);
        GUILayout.EndArea();
    }

    void DrawConnect(NetworkManager net)
    {
        GUILayout.Label("your name");
        PlayerName = GUILayout.TextField(PlayerName);
        if (GUILayout.Button("Host"))
        {
            Transport().SetConnectionData("127.0.0.1", Port, "0.0.0.0");
            net.StartHost();
        }
        GUILayout.Label("host address");
        address = GUILayout.TextField(address);
        if (GUILayout.Button("Join"))
        {
            Transport().SetConnectionData(address, Port);
            net.StartClient();
        }
    }

    void DrawRoom(NetworkManager net, Lobby lobby)
    {
        GUILayout.Label(lobby.Status.Value.ToString());
        foreach (var row in lobby.Players)
            GUILayout.Label((row.Ready ? "[x] " : "[ ] ") + row.Name);

        if (GUILayout.Button("Ready")) lobby.Ready();
        if (net.IsHost && GUILayout.Button("Start")) lobby.StartGame();
        if (GUILayout.Button("Leave")) net.Shutdown();

        GUILayout.Space(10);
        foreach (var l in lobby.Chat) GUILayout.Label(l);
        GUILayout.BeginHorizontal();
        line = GUILayout.TextField(line);
        if (GUILayout.Button("Send", GUILayout.Width(60)))
        {
            lobby.Say(line);
            line = "";
        }
        GUILayout.EndHorizontal();
    }

    static UnityTransport Transport() =>
        NetworkManager.Singleton.GetComponent<UnityTransport>();
}
