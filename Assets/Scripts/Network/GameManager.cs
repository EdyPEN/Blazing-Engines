using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : NetworkBehaviour
{
    public GameObject PlayerPrefab;
    public static string LobbyScene = "OnlineMenu";   // set by the lobby

    public override void OnNetworkSpawn()
    {
        NetworkManager.OnClientStopped += OnStopped;
        if (!IsServer) return;
        //foreach (var id in NetworkManager.ConnectedClientsIds)
        //    SpawnPlayer(id);
        //NetworkManager.OnClientConnectedCallback += SpawnPlayer;
    }

    public override void OnNetworkDespawn()
    {
        NetworkManager.OnClientStopped -= OnStopped;
        if (IsServer)
            NetworkManager.OnClientConnectedCallback -= SpawnPlayer;
    }

    // Server only. Instantiate makes it here; Spawn makes it everywhere.
    void SpawnPlayer(ulong clientId)
    {
        //if (player1)
        {
            var player = Instantiate(PlayerPrefab);
            var net = player.GetComponent<NetworkObject>();
            net.SpawnAsPlayerObject(clientId);
        }
    }

    // The host left, or we did. Netcode is down, so plain scene loading.
    void OnStopped(bool wasHost)
    {
        if (EndScreen.Showing) return;
        Destroy(NetworkManager.Singleton.gameObject);
        SceneManager.LoadScene(LobbyScene);
    }
}