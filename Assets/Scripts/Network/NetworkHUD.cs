using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

// Getting a session going before there is a lobby: say who you are, then
// one laptop hosts and the others type the host's address and join. The
// name is a static so a player can read it when it spawns.
public class NetworkHud : MonoBehaviour
{
    public static string PlayerName = "ana";

    const ushort Port = 7777;
    string address = "127.0.0.1";

    void OnGUI()
    {
        var net = NetworkManager.Singleton;
        GUILayout.BeginArea(new Rect(20, 20, 260, 170), GUI.skin.box);
        if (net.IsServer || net.IsClient)
        {
            GUILayout.Label((net.IsHost ? "hosting as " : "joined as ") + PlayerName);
            if (GUILayout.Button("Leave")) net.Shutdown();
        }
        else
        {
            GUILayout.Label("your name");
            PlayerName = GUILayout.TextField(PlayerName);
            if (GUILayout.Button("Host")) Host();
            GUILayout.Label("host address");
            address = GUILayout.TextField(address);
            if (GUILayout.Button("Join")) Join(address);
        }
        GUILayout.EndArea();
    }

    void Host()
    {
        Transport().SetConnectionData("127.0.0.1", Port, "0.0.0.0");
        NetworkManager.Singleton.StartHost();
    }

    void Join(string ip)
    {
        Transport().SetConnectionData(ip, Port);
        NetworkManager.Singleton.StartClient();
    }

    static UnityTransport Transport() =>
        NetworkManager.Singleton.GetComponent<UnityTransport>();
}
