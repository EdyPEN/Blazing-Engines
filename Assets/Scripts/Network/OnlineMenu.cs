using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The online menu's buttons call these methods; the menu itself is built
// in the editor (OnlineMenu scene). Host or join with a code, wait for the
// others, and the host starts the match in MainScene for everyone.
public class OnlineMenu : MonoBehaviour
{
    public InputField CodeField;
    public GameObject ConnectPanel, RoomPanel, StartButton;
    public Text CodeText, PlayersText, StatusText;
    public CanvasGroup Buttons;

    OnlineSession online;

    const string NeedTwoPlayers = "game needs 2 players to start";

    CancellationTokenSource searching;

    void Start()
    {
        // OnlineSession sits on the NetworkManager, which Netcode keeps
        // alive across scene loads, so the session goes with us to MainScene.
        online = NetworkManager.Singleton.GetComponent<OnlineSession>();
        online.Ended += ShowStatus;
    }

    void OnDestroy()
    {
        if (online != null) online.Ended -= ShowStatus;
    }

    // The panels follow the session, so a session that ends brings the
    // connect panel back on its own.
    void Update()
    {
        var net = NetworkManager.Singleton;
        ConnectPanel.SetActive(!online.InSession);
        RoomPanel.SetActive(online.InSession);
        if (!online.InSession) return;
        CodeText.text = online.Code;
        StartButton.SetActive(net.IsHost);
        if (net.ConnectedClientsIds.Count >= 2 && StatusText.text == NeedTwoPlayers)
            ShowStatus("");
        PlayersText.text = net.IsHost
            ? "players in: " + net.ConnectedClientsIds.Count
            : "waiting for the host to start";
    }

    // The name is set before connecting: PlayerIdentity reads it when the
    // player spawns in MainScene.
    public void HostOnline()
    {
        Run(online.Host(), "Creating the session…");
    }

    public void JoinOnline()
    {
        Run(online.Join(CodeField.text), "Joining…");
    }
    public void FindMatch()
    {
        Run(online.FindMatch(), "Searching…");
    }

    public void CancelFindMatch() => searching?.Cancel();


    public async void BackToMainMenu()
    {
        searching?.Cancel();
        NetworkManager net = NetworkManager.Singleton;

        if (net != null)
        {
            if (net.IsListening)
                net.Shutdown();

            while (net != null && net.ShutdownInProgress)
                await Task.Yield();

            if (net != null)
                Destroy(net.gameObject);
        }

        SceneManager.LoadScene("MainMenu");
    }

    public void CopyCode() => GUIUtility.systemCopyBuffer = online.Code;
    public void Leave() => Run(online.Leave(), "Leaving…");

    public void StartMatch()
    {
        // Server only: the host loads MainScene through Netcode, and every
        // connected client is moved to the same scene with it.
        var net = NetworkManager.Singleton;
        if (!net.IsServer) return;
        if (net.ConnectedClientsIds.Count < 2)
        {
            ShowStatus(NeedTwoPlayers);
            return;
        }
        net.SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
    }

    void ShowStatus(string text) => StatusText.text = text;

    // Online requests take a while. The buttons stay off until the request
    // ends, and an error shows on the menu, not only in the console.
    async void Run(Task request, string doing)
    {
        Buttons.interactable = false;
        ShowStatus(doing);
        try { await request; ShowStatus(""); }
        catch (Exception e) { ShowStatus(e.Message); }
        Buttons.interactable = true;
    }
}