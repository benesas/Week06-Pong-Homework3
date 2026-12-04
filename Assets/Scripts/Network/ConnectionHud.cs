#if WEEK09_EOS_READY
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using FishNet;
using FishNet.Managing;
using FishNet.Plugins.FishyEOS.Util;
using FishNet.Transporting;
using FishNet.Transporting.FishyEOSPlugin;
using UnityEngine;

public class ConnectionHud : MonoBehaviour
{
    [SerializeField] private bool showDebugDetails;
    private NetworkManager _nm;
    private FishyEOS _transport;
    private LocalConnectionState _serverState = LocalConnectionState.Stopped;
    private LocalConnectionState _clientState = LocalConnectionState.Stopped;
    private string _myId = "";
    private string _hostId = "";
    private bool _forceRelay, _hosting, _stopping, _wasConnected;
    private string _status = "Enter the host's 32-character Product User ID to join.";
    private float _connectStarted;
    private P2PInterface _p2p;
    private ulong _peerNotification;
    private readonly Dictionary<string, NetworkConnectionType> _peers = new Dictionary<string, NetworkConnectionType>();
    private static string _flash = "";
    private static float _flashUntil;

    public string MyId => _myId;
    public string Status => _status;
    public bool ForceRelay { get => _forceRelay; set { if (IsIdle) _forceRelay = value; } }
    public bool IsIdle => _serverState == LocalConnectionState.Stopped && _clientState == LocalConnectionState.Stopped;
    public static bool IsValidProductUserId(string value) => !string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value.Trim(), "\\A[0-9a-fA-F]{32}\\z");
    public static void Flash(string text) { _flash = text; _flashUntil = Time.unscaledTime + 2f; }

    private void Start()
    {
        _nm = InstanceFinder.NetworkManager;
        if (_nm == null || !(_nm.TransportManager.Transport is FishyEOS))
        {
            _status = "Select Week09 > Prepare P2P project before playing.";
            Debug.LogError("[P2P] FishyEOS must be the active transport.");
            enabled = false;
            return;
        }
        _transport = (FishyEOS)_nm.TransportManager.Transport;
        _nm.ServerManager.OnServerConnectionState += OnServerState;
        _nm.ClientManager.OnClientConnectionState += OnClientState;
        string[] args = Environment.GetCommandLineArgs();
        _forceRelay = Array.IndexOf(args, "-force-relay") >= 0;
        if (Array.IndexOf(args, "-p2p-host") >= 0 || Array.IndexOf(args, "-host") >= 0) HostP2P();
        int join = Array.IndexOf(args, "-p2p-join");
        if (join >= 0 && join + 1 < args.Length) { _hostId = args[join + 1]; JoinP2P(); }
    }

    private void Update()
    {
        if (!IsIdle && _connectStarted > 0 && !_wasConnected && Time.unscaledTime - _connectStarted > 45f)
        {
            StopHost();
            _status = "Connection timed out. Check the Epic credentials, Peer2Peer policy, host ID and second PC.";
        }
    }

    public void HostP2P()
    {
        if (_nm == null || !IsIdle) return;
        _hosting = true; _wasConnected = false; _stopping = false; _myId = ""; _peers.Clear();
        if (!ConfigureRelay()) { _hosting = false; return; }
        _status = "Authenticating with EOS and starting the host...";
        _connectStarted = Time.unscaledTime;
        if (!_nm.ServerManager.StartConnection()) { _status = "Host could not start. Check the Console."; _hosting = false; }
    }

    public void JoinP2P()
    {
        if (_nm == null || !IsIdle) return;
        _hostId = _hostId.Trim();
        if (!IsValidProductUserId(_hostId)) { _status = "The host ID must contain exactly 32 hexadecimal characters."; return; }
        _hosting = false; _wasConnected = false; _stopping = false; _peers.Clear();
        if (!ConfigureRelay()) return;
        ProductUserId local = EOS.LocalProductUserId;
        if (local != null && string.Equals(local.ToString(), _hostId, StringComparison.OrdinalIgnoreCase))
        { _status = "You cannot join yourself. Ask a partner on a second PC to host."; return; }
        _transport.RemoteProductUserId = _hostId;
        _status = "Authenticating with EOS and connecting to the host...";
        _connectStarted = Time.unscaledTime;
        if (!_nm.ClientManager.StartConnection()) _status = "Join could not start. Check the Console.";
    }

    private bool ConfigureRelay()
    {
        if (!Week09EosConfiguration.IsReady(out string reason)) { _status = reason; Debug.LogWarning("[P2P] " + reason); return false; }
        try
        {
            _p2p = EOS.GetCachedP2PInterface();
            if (_p2p == null) { _status = "EOS platform initialization failed. Check the local configuration."; return false; }
            var options = new SetRelayControlOptions { RelayControl = _forceRelay ? RelayControl.ForceRelays : RelayControl.AllowRelays };
            Result result = _p2p.SetRelayControl(ref options);
            if (result != Result.Success) { _status = "Could not apply relay policy: " + result; return false; }
            Debug.Log("[P2P] Relay policy before connection: " + options.RelayControl);
            return true;
        }
        catch (Exception)
        {
            _status = "EOS initialization failed. Check the locally configured product, client and deployment.";
            Debug.LogWarning("[P2P] " + _status);
            return false;
        }
    }

    private void OnServerState(ServerConnectionStateArgs args)
    {
        _serverState = args.ConnectionState;
        if (_serverState == LocalConnectionState.Started)
        {
            _myId = _transport.LocalProductUserId;
            if (!IsValidProductUserId(_myId)) { _status = "EOS returned an invalid local Product User ID."; StopHost(); return; }
            WatchConnections();
            Debug.Log("[P2P] MY ID: " + _myId);
            _status = "Host ready. Copy MY ID and send it to your partner on a second PC.";
            if (_hosting && _clientState == LocalConnectionState.Stopped) _nm.ClientManager.StartConnection();
        }
        else if (_serverState == LocalConnectionState.Stopped)
        {
            _myId = "";
            if (_hosting && !_stopping) _status = "Host stopped. Check Epic authentication and the Peer2Peer client policy.";
            StopWatchingConnections();
        }
    }

    private void OnClientState(ClientConnectionStateArgs args)
    {
        _clientState = args.ConnectionState;
        if (_clientState == LocalConnectionState.Started)
        {
            _wasConnected = true; _connectStarted = 0;
            if (!_hosting) { WatchConnections(); _status = "Connected to the host. Play to 3 points."; }
        }
        else if (_clientState == LocalConnectionState.Stopped)
        {
            if (!_hosting && _wasConnected && !_stopping) { _status = "HOST LEFT"; Debug.Log("[P2P] HOST LEFT"); }
            else if (!_hosting && !_wasConnected && !_stopping) _status = "Connection failed. Check the host ID, matching credentials and second PC.";
            if (!_hosting) { StopWatchingConnections(); _wasConnected = false; }
        }
    }

    private void WatchConnections()
    {
        if (_peerNotification != 0) return;
        _p2p = EOS.GetCachedP2PInterface();
        ProductUserId local = EOS.LocalProductUserId;
        if (_p2p == null || local == null) return;
        var options = new AddNotifyPeerConnectionEstablishedOptions { LocalUserId = local, SocketId = new SocketId { SocketName = _transport.SocketName } };
        _peerNotification = _p2p.AddNotifyPeerConnectionEstablished(ref options, null, OnPeer);
        if (_peerNotification == 0) Debug.LogWarning("[P2P] Connection monitoring could not be registered.");
    }

    private void OnPeer(ref OnPeerConnectionEstablishedInfo info)
    {
        string peer = info.RemoteUserId.ToString();
        _peers[peer] = info.NetworkType;
        Debug.Log("[P2P] " + peer + ": " + info.NetworkType);
    }

    private void StopWatchingConnections()
    {
        if (_p2p != null && _peerNotification != 0) _p2p.RemoveNotifyPeerConnectionEstablished(_peerNotification);
        _peerNotification = 0; _peers.Clear();
    }

    public void StopHost()
    {
        if (_nm == null) return;
        _stopping = true; _myId = ""; _connectStarted = 0;
        StopWatchingConnections();
        _nm.ClientManager.StopConnection();
        _nm.ServerManager.StopConnection(true);
        _wasConnected = false; _hosting = false;
        _status = "Stopped. You can host or join again.";
    }

    public bool CopyMyId()
    {
        if (_serverState != LocalConnectionState.Started || !IsValidProductUserId(_myId)) return false;
        GUIUtility.systemCopyBuffer = _myId;
        Flash("ID COPIED");
        return true;
    }

    private void OnDestroy()
    {
        StopWatchingConnections();
        if (_nm == null) return;
        _nm.ServerManager.OnServerConnectionState -= OnServerState;
        _nm.ClientManager.OnClientConnectionState -= OnClientState;
    }

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(12, 12, 300, Screen.height - 24));
        GUILayout.BeginVertical(GUI.skin.box);
        GUILayout.Label("<b><size=22>PONG - Epic P2P</size></b>", Rich());
        GUILayout.Label("Host-authoritative star | FishyEOS");
        if (_nm != null && _transport != null)
        {
            if (IsIdle)
            {
                _forceRelay = GUILayout.Toggle(_forceRelay, "Force relay");
                GUILayout.Label(_forceRelay ? "Relay only: enable on both PCs before connecting." : "Direct when possible; Epic relay when needed.", Rich());
                if (GUILayout.Button("Host P2P", GUILayout.Height(30))) HostP2P();
                if (GUILayout.Button("Start Host")) HostP2P();
                GUILayout.Space(6);
                GUILayout.Label("Host Product User ID (32 characters)");
                _hostId = GUILayout.TextField(_hostId, 128);
                if (GUILayout.Button("Join P2P", GUILayout.Height(30))) JoinP2P();
            }
            else if (GUILayout.Button(_hosting ? "Stop Host" : "Disconnect / Cancel", GUILayout.Height(30))) StopHost();
            GUILayout.Space(6);
            GUILayout.Label(_status, Rich());
            if (_serverState == LocalConnectionState.Started && !string.IsNullOrEmpty(_myId))
            {
                GUILayout.Label("<b>MY ID:</b>", Rich());
                GUILayout.TextField(_myId);
                if (GUILayout.Button("Copy")) CopyMyId();
            }
            if (_clientState == LocalConnectionState.Started) GUILayout.Label("RTT (ping): " + _nm.TimeManager.RoundTripTime + " ms");
            foreach (var peer in _peers) GUILayout.Label("Route: " + peer.Value);
            GUILayout.Space(6);
            GUILayout.Label("W/S or Up/Down: move | Space: serve");
            GameState gs = GameState.Instance;
            if (gs != null)
            {
                GUILayout.Label($"<b><size=24>LEFT  {gs.LeftScore.Value}  :  {gs.RightScore.Value}  RIGHT</size></b>", Rich());
                PaddleController me = PaddleController.Local;
                GUILayout.Label("I am: " + (me == null ? "not playing" : PaddleController.SideName(me.Side.Value)));
                GUILayout.Label("Serve: " + PaddleController.SideName(gs.ServingSide.Value));
                if (Math.Max(gs.LeftScore.Value, gs.RightScore.Value) >= 3) GUILayout.Label("MATCH REACHED 3 POINTS");
                if (showDebugDetails) foreach (string line in gs.Feed) GUILayout.Label(line);
            }
            if (showDebugDetails) { GUILayout.Label("C: spam | X: oversized input | T: teleport | G: score 9"); GUILayout.Label("Server: " + _serverState + " | Client: " + _clientState); }
        }
        else GUILayout.Label(_status);
        if (Time.unscaledTime < _flashUntil) GUILayout.Label("<b><color=#ffcc55>" + _flash + "</color></b>", Rich());
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }

    private static GUIStyle Rich() => new GUIStyle(GUI.skin.label) { richText = true, wordWrap = true };
}

#else
public class ConnectionHud : UnityEngine.MonoBehaviour { public static void Flash(string text) { UnityEngine.Debug.Log(text); } private void OnGUI() { UnityEngine.GUI.Label(new UnityEngine.Rect(20,20,700,60), "Install EOS using Week09 > Install EOS packages, then prepare the P2P project."); } }
#endif
