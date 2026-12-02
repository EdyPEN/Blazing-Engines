using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;

// Connecting over the internet: host a session and get a short code, or
// join one with that code. Only HOW we connect changes, not the game.
public class OnlineSession : MonoBehaviour
{
    // Some networks block UDP. WebSockets (WSS) is TCP on port 443, like
    // HTTPS, so it gets through almost anywhere, but TCP waits for every
    // lost packet, which adds lag. The default is UDP with DTLS encryption.
    public bool UseWebSockets;

    ISession session;
    public string Code => session?.Code;
    public bool InSession => session != null;
    public event Action<string> Ended;

    CancellationTokenSource searching;

    // On quit the SDK leaves the session by itself (Application.quitting).
    void Start() => NetworkManager.Singleton.OnClientStopped += OnNetworkStopped;

    public async Task<string> Host()
    {
        await SignIn();
        // CreateSessionAsync does five steps for us:
        // 1. creates a Lobby: the "room" in the cloud, with a short code;
        // 2. asks Relay for an allocation: a slot on a public relay server;
        // 3. puts the relay's join code inside the lobby, for the guests;
        // 4. points our Unity Transport at that relay server;
        // 5. starts the NetworkManager as host.
        // Relay beats NAT: both machines connect OUT to the relay, and
        // routers let outgoing connections through.
        var options = new SessionOptions { MaxPlayers = 4 }.WithRelayNetwork().WithNetworkOptions(Protocol());
        Track(await MultiplayerService.Instance.CreateSessionAsync(options));
        return session.Code;
    }
    SessionOptions HostOptions() =>
        new SessionOptions { MaxPlayers = 4 }.WithRelayNetwork().WithNetworkOptions(Protocol());

    public async Task Join(string code)
    {
        await SignIn();
        // The mirror image: find the Lobby by its code, read the relay join
        // code inside it, join that Relay allocation, point our Transport
        // at the relay, start the NetworkManager as client.
        var options = new JoinSessionOptions().WithNetworkOptions(Protocol());
        Track(await MultiplayerService.Instance.JoinSessionByCodeAsync(code.Trim().ToUpperInvariant(), options));
    }

    public async Task FindMatch()
    {
        await SignIn();
        searching = new CancellationTokenSource();
        var ticket = new MatchmakerOptions { QueueName = "default-queue" };
        try { Track(await MultiplayerService.Instance.MatchmakeSessionAsync(ticket, HostOptions(), searching.Token)); }
        // We pressed Cancel: that's not an error.
        catch (SessionException e) when (e.Error == SessionError.MatchmakerCancelled) { }
        // The pool waited 30 s and found nobody to match us with.
        catch (SessionException e) when (e.Error == SessionError.MatchmakerAssignmentTimeout)
        { throw new Exception("No match found. Try again."); }
        finally { searching = null; }
    }

    public void CancelFindMatch() => searching?.Cancel();


    public async Task Leave()
    {
        if (session == null) return;
        var leaving = session;
        session = null; // we chose to leave, so this is not an "Ended"
        // Takes us out of the Lobby (no ghost player) and shuts the
        // NetworkManager down for us. When the host leaves, the Lobby is deleted.
        await leaving.LeaveAsync();
    }

    void Track(ISession s)
    {
        session = s;
        // RemovedFromSession: the Lobby no longer lists us (we were kicked out).
        s.RemovedFromSession += () => End("removed from the session");
        // Deleted: the host left, so the Lobby (the room) no longer exists.
        s.Deleted += () => End("the host closed the session");
    }

    // The network stopped but we never called Leave: the host quit or the
    // connection dropped. Leave the Lobby too, so the next Host/Join starts clean.
    async void OnNetworkStopped(bool wasHost)
    {
        var lost = session;
        End("lost the connection to the host");
        if (lost != null) await lost.LeaveAsync();
    }

    void End(string reason)
    {
        if (session == null) return;
        session = null;
        Ended?.Invoke(reason);
    }

    NetworkOptions Protocol()
    {
        // The SDK asks Relay for WSS, but the Transport must also be told.
        NetworkManager.Singleton.GetComponent<UnityTransport>().UseWebSockets = UseWebSockets;
        return new NetworkOptions { RelayProtocol = UseWebSockets ? RelayProtocol.WSS : RelayProtocol.Default };
    }

    static async Task SignIn()
    {
        if (UnityServices.State == ServicesInitializationState.Uninitialized)
        {
            // Each running copy needs its own profile (its own anonymous player);
            // two windows on one PC would otherwise be the same player twice.
            string profile = "p" + Guid.NewGuid().ToString("N").Substring(0, 8);
            await UnityServices.InitializeAsync(new InitializationOptions().SetProfile(profile));
        }
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }
}
