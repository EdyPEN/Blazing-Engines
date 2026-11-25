using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

// Shows the round-trip time to the server in a corner; F1 hides it.
// Display only: it changes nothing in the game.
public class NetStats : MonoBehaviour
{
    bool visible = true;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) visible = !visible;
    }

    void OnGUI()
    {
        var net = NetworkManager.Singleton;
        if (!visible || net == null || !net.IsClient) return;
        GUI.Label(new Rect(Screen.width - 140, 10, 130, 24), Rtt(net));
    }

    static string Rtt(NetworkManager net)
    {
        // The host IS the server: its inputs never cross the network, so
        // its round trip is 0. Every guest waits a full round trip for the
        // server to answer. That is the host advantage.
        if (net.IsHost) return "host: 0 ms";
        var transport = net.GetComponent<UnityTransport>();
        return "RTT: " + transport.GetCurrentRtt(NetworkManager.ServerClientId) + " ms";
    }
}
