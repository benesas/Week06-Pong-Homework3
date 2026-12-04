using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
#if WEEK09_EOS_READY
using FishNet.Managing;
using FishNet.Transporting;
using FishNet.Transporting.FishyEOSPlugin;
#endif

public static class Week09Validation
{
    [MenuItem("Week09/Run local validation (no EOS session)")]
    public static void Run()
    {
#if WEEK09_EOS_READY
        Week09Setup.Prepare();
        var checks = new List<string>();
        var manager = UnityEngine.Object.FindFirstObjectByType<NetworkManager>();
        var transport = manager.GetComponent<FishNet.Managing.Transporting.TransportManager>().Transport as FishyEOS;
        Require(transport != null && transport.SocketName == "FishyEOS" && transport.AutoAuthenticate, "FishyEOS scene selection", checks);
        Require(UnityEngine.Object.FindObjectsByType<PlayEveryWare.EpicOnlineServices.EOSManager>(FindObjectsSortMode.None).Length == 0, "No manually added EOSManager", checks);
        Require(ConnectionHud.IsValidProductUserId("0123456789abcdef0123456789abcdef"), "32-character ID accepted", checks);
        foreach (string invalid in new[] { "", "127.0.0.1", "K7PQ2M", new string('g', 32), new string('a', 31), new string('a', 33) })
            Require(!ConnectionHud.IsValidProductUserId(invalid), "Invalid ID rejected (length " + invalid.Length + ")", checks);
        var go = new GameObject("Week09Validation temporary HUD");
        var hud = go.AddComponent<ConnectionHud>();
        string oldClipboard = GUIUtility.systemCopyBuffer;
        try
        {
            Set(hud, "_nm", manager);
            Set(hud, "_transport", transport);
            Set(hud, "_hostId", "127.0.0.1");
            hud.JoinP2P();
            Require(hud.Status.Contains("32 hexadecimal"), "Join rejects IP before attempting authentication", checks);
            if (!Week09EosConfiguration.IsReady(out _))
            {
                hud.HostP2P();
                Require(hud.IsIdle && hud.MyId == "" && hud.Status.Contains("EOS configuration"), "Missing configuration leaves connections stopped without fake ID", checks);
            }
            Set(hud, "_serverState", LocalConnectionState.Started);
            Set(hud, "_myId", "0123456789abcdef0123456789abcdef");
            Require(hud.CopyMyId() && GUIUtility.systemCopyBuffer == hud.MyId, "Clipboard helper exact copy with synthetic test ID", checks);
            Set(hud, "_serverState", LocalConnectionState.Stopped);
            Require(!hud.CopyMyId(), "Copy blocked after server stops", checks);
            Set(hud, "_hosting", false);
            Set(hud, "_stopping", false);
            Set(hud, "_wasConnected", true);
            typeof(ConnectionHud).GetMethod("OnClientState", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(hud, new object[] { new ClientConnectionStateArgs(LocalConnectionState.Stopped, 0) });
            Require(hud.Status == "HOST LEFT", "Disconnect message handler with synthetic state event", checks);
        }
        finally
        {
            GUIUtility.systemCopyBuffer = oldClipboard;
            UnityEngine.Object.DestroyImmediate(go);
        }
        Directory.CreateDirectory("Week09");
        string text = "Local validation only - no live Epic authentication or second-PC session was performed.\n" + string.Join("\n", checks) + "\n";
        File.WriteAllText("Week09/local-validation.txt", text);
        Debug.Log("[Week09Validation] COMPLETE: " + checks.Count + " checks passed. No live EOS session claimed.");
#else
        throw new InvalidOperationException("EOS dependencies must finish compiling before validation.");
#endif
    }

    private static void Set(object obj, string field, object value) => obj.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(obj, value);
    private static void Require(bool passed, string name, List<string> checks)
    {
        if (!passed) throw new InvalidOperationException("Validation failed: " + name);
        checks.Add("PASS: " + name);
    }
}
