#if WEEK09_EOS_READY && (UNITY_EDITOR || DEVELOPMENT_BUILD)
using System;
using System.Collections;
using System.IO;
using FishNet;
using UnityEngine;

public class Week09HostProbe : MonoBehaviour
{
    [Serializable]
    private class Report
    {
        public string test = "Single-PC host smoke test; not a partner session";
        public string recordedUtc = DateTime.UtcNow.ToString("O");
        public bool authenticatedHost, leftPaddle, clipboardExact, stoppedIdCleared, stoppedCopyBlocked;
        public bool secondPcTestPerformed = false;
        public bool forceRelayPolicyRequested;
        public long measuredHostRttMs;
        public string productUserId = "", status = "";
    }

    private string _directory;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch()
    {
        string[] args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, "-p2p-probe");
        if (index < 0 || index + 1 >= args.Length) return;
        var go = new GameObject("Week09 actual host probe");
        go.AddComponent<Week09HostProbe>()._directory = args[index + 1];
    }

    private IEnumerator Start()
    {
        var report = new Report();
        Directory.CreateDirectory(_directory);
        yield return null;
        ConnectionHud hud = FindFirstObjectByType<ConnectionHud>();
        float deadline = Time.realtimeSinceStartup + 60f;
        while (Time.realtimeSinceStartup < deadline)
        {
            if (hud != null && ConnectionHud.IsValidProductUserId(hud.MyId) && PaddleController.Local != null) break;
            if (hud != null && hud.Status.Contains("configuration")) break;
            yield return null;
        }
        if (hud != null)
        {
            report.productUserId = hud.MyId;
            report.forceRelayPolicyRequested = hud.ForceRelay;
            report.authenticatedHost = ConnectionHud.IsValidProductUserId(hud.MyId) && InstanceFinder.NetworkManager.ServerManager.Started;
            report.measuredHostRttMs = (long)InstanceFinder.NetworkManager.TimeManager.RoundTripTime;
            report.leftPaddle = PaddleController.Local != null && PaddleController.SideName(PaddleController.Local.Side.Value) == "LEFT";
            string before = GUIUtility.systemCopyBuffer;
            report.clipboardExact = report.authenticatedHost && hud.CopyMyId() && GUIUtility.systemCopyBuffer == hud.MyId;
            GUIUtility.systemCopyBuffer = before;
            report.status = hud.Status;
            if (report.authenticatedHost) Debug.developerConsoleVisible = false;
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(_directory, "host.png"));
            yield return new WaitForSecondsRealtime(1f);
            hud.StopHost();
            yield return new WaitForSecondsRealtime(1f);
            report.stoppedIdCleared = hud.MyId == "";
            report.stoppedCopyBlocked = !hud.CopyMyId();
        }
        File.WriteAllText(Path.Combine(_directory, "host-result.json"), JsonUtility.ToJson(report, true));
        Debug.Log("[Week09Probe] Host-only test recorded. Authenticated host: " + report.authenticatedHost + ". No second-PC test performed.");
        Application.Quit(report.authenticatedHost && report.leftPaddle && report.clipboardExact && report.stoppedIdCleared && report.stoppedCopyBlocked ? 0 : 2);
    }
}
#endif
