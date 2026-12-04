#if WEEK09_EOS_READY
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

public static class Week09Finish
{
    [Serializable]
    private class ProbeResult
    {
        public bool authenticatedHost, leftPaddle, clipboardExact, stoppedIdCleared, stoppedCopyBlocked, secondPcTestPerformed, forceRelayPolicyRequested;
        public string productUserId, recordedUtc;
        public long measuredHostRttMs;
    }

    [MenuItem("Week09/Build, verify real host and export public package")]
    public static async void Run()
    {
        try
        {
            Week09Validation.Run();
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-week09-skip-build") < 0) Week09Setup.Build();
            string executable = Argument("-week09-build-output", "Builds/Windows/PongP2P.exe");
            string run = Path.GetFullPath("Logs/Week09HostTests/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
            ProbeResult allow = await Probe(executable, run, false);
            ProbeResult force = await Probe(executable, run, true);
            WriteVerification(allow, force);
            CopyDirectory("Week09", "Assets/Week09/Documentation");
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Week09Setup.Export();
            Debug.Log("[Week09Finish] COMPLETE: build, 2 real host starts, ID/Copy/Stop checks and public export. Second-PC tests remain pending.");
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-week09-exit") >= 0) EditorApplication.Exit(0);
        }
        catch (Exception ex)
        {
            Debug.LogError("[Week09Finish] Failed: " + ex.GetType().Name + ". No credential values are printed here.\n" + ex.StackTrace);
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-week09-exit") >= 0) EditorApplication.Exit(1);
        }
    }

    private static async Task<ProbeResult> Probe(string executable, string run, bool force)
    {
        string phase = force ? "ForceRelays" : "AllowRelays";
        string directory = Path.Combine(run, phase);
        Directory.CreateDirectory(directory);
        string log = Path.Combine(directory, "player.log");
        string bootstrapper = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(executable)), "EOSBootstrapper.exe");
        string file = File.Exists(bootstrapper) ? bootstrapper : Path.GetFullPath(executable);
        string args = "-p2p-host -p2p-probe " + Quote(directory) + " -logFile " + Quote(log) + (force ? " -force-relay" : "");
        using (Process process = Process.Start(new ProcessStartInfo(file, args) {
            UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden,
            WorkingDirectory = Path.GetDirectoryName(Path.GetFullPath(executable))
        }))
        {
            string json = Path.Combine(directory, "host-result.json");
            DateTime deadline = DateTime.UtcNow.AddSeconds(100);
            while (!File.Exists(json) && DateTime.UtcNow < deadline) await Task.Delay(250);
            if (!File.Exists(json)) throw new TimeoutException("Host probe did not produce a result.");
            await Task.Delay(1500);
            ProbeResult result = JsonUtility.FromJson<ProbeResult>(await ReadSharedText(json));
            if (!result.authenticatedHost || !result.leftPaddle || !result.clipboardExact || !result.stoppedIdCleared || !result.stoppedCopyBlocked || result.secondPcTestPerformed || result.forceRelayPolicyRequested != force)
                throw new InvalidOperationException("A real host check failed. Inspect the local result.");
            await Task.Delay(750);
            string evidence = Path.Combine("Week09/Evidence", phase);
            Directory.CreateDirectory(evidence);
            File.Copy(json, Path.Combine(evidence, "host-result.json"), true);
            File.Copy(Path.Combine(directory, "host.png"), Path.Combine(evidence, "host.png"), true);
            string[] safeLines = (await ReadSharedText(log)).Split('\n').Select(line => line.TrimEnd('\r')).Where(line => line.StartsWith("[P2P]", StringComparison.Ordinal) || line.StartsWith("[Week09Probe]", StringComparison.Ordinal)).ToArray();
            File.WriteAllLines(Path.Combine(evidence, "connection-summary.txt"), safeLines);
            Debug.Log("[Week09Finish] " + phase + ": real host authenticated, LEFT paddle, exact Copy and cleared ID on Stop. No remote peer tested.");
            return result;
        }
    }

    private static void WriteVerification(ProbeResult allow, ProbeResult force)
    {
        string text = "# Actual verification - Homework 5\n\n" +
            "Verified on " + DateTime.UtcNow.ToString("yyyy-MM-dd") + " using Unity 6000.3.2f1 on Windows.\n\n" +
            "## Completed checks\n\n" +
            "- Branch p2p was created and pushed. EOS configuration is ignored before installation.\n" +
            "- Epic organization benesas, product Pong-benesas, Peer2Peer policy and PongP2P client were created with the owner's approvals.\n" +
            "- Five local Epic values and a locally generated encryption key were saved without printing secrets; the clipboard was cleared.\n" +
            "- The Windows Development player compiled successfully with the bundled EOS SDK and compatible FishyEOS source.\n" +
            "- Scene validation confirms active FishyEOS, SocketName FishyEOS, Auto Authenticate enabled and no manually saved EOSManager.\n" +
            "- Local helper checks passed; see local-validation.txt. Synthetic ID/event checks in that file are explicitly local unit checks.\n" +
            "- Two actual EOS host sessions authenticated, one with AllowRelays and one with ForceRelays applied before startup. Both created the LEFT paddle and obtained a real 32-character Product User ID.\n" +
            "- In both real sessions, Copy matched the actual ID exactly, Stop Host cleared the ID and Copy was blocked after stopping.\n" +
            "- Paddle, ball and score scripts have no Git differences from the starting project.\n\n" +
            "## Actual host results\n\n" +
            "| Host startup policy | Authentication / LEFT / Copy / Stop | Measured local host RTT | Remote peer route |\n" +
            "| --- | --- | --- | --- |\n" +
            "| AllowRelays | Passed | " + allow.measuredHostRttMs + " ms | Not measured: no second PC |\n" +
            "| ForceRelays | Passed | " + force.measuredHostRttMs + " ms | Not measured: no second PC |\n\n" +
            "![Actual AllowRelays host](Evidence/AllowRelays/host.png)\n\n" +
            "![Actual ForceRelays host](Evidence/ForceRelays/host.png)\n\n" +
            "JSON results and whitelisted application log summaries are stored next to each screenshot. Raw SDK logs stay under ignored Logs, because authentication logs do not belong in a public submission.\n\n" +
            "The first-ever device login initially reported missing local device credentials, then FishyEOS created the device identity and authenticated successfully. The final captures use the established identity. The development-console overlay is hidden only after successful authentication in the optional probe.\n\n" +
            "## Packaging fixes\n\n" +
            "The obsolete FishyEOS Password enum case was removed for EOS SDK compatibility. An EOS-version assembly constraint lets the import installer compile first. The bundled EOS archive includes the required Windows bootstrapper tools. Optional SDK samples, documentation and debug symbols were omitted; source and native runtime code are unchanged. The old Unity Relay and Multiplayer Play Mode packages were removed from p2p; the old assignment remains on main.\n\n" +
            "## Not completed\n\n" +
            "- A real partner on a second PC, shared configuration, a match to 3 and two same-game screenshots.\n" +
            "- The guest's real HOST LEFT behavior after the host stops during a rally. The local message handler check does not prove this network case.\n" +
            "- Actual DirectConnection / RelayedConnection observations with a remote peer and measured guest RTT comparison. A host-only ForceRelays startup does not prove that a remote relay path was used.\n" +
            "- Exact matching with lecture Notes 5.1, 5.2 and 6; those notes were not supplied.\n" +
            "- Timely submission before the instructor's deadline; the deadline date was not supplied.\n\n" +
            "No single-PC result is presented as the required second-PC test.\n";
        File.WriteAllText("Week09/VERIFICATION.md", text);
        string readme = File.ReadAllText("Week09/README.md");
        readme = readme.Replace("| Host P2P, Join P2P, 32-character ID, Copy, Stop Host | Implemented; live authentication and ID require the Epic configuration |", "| Host P2P, 32-character ID, Copy, Stop Host | Verified in two real EOS host sessions; remote Join still needs a second PC |");
        readme = readme.Replace("Authentication-dependent ID display and clipboard verification remain pending a valid local Epic configuration. No placeholder ID is displayed as a real identity.", "Real ID display, exact clipboard Copy and ID cleanup after Stop were verified in two actual EOS host sessions. See VERIFICATION.md and the actual host captures. Remote Join still requires a second PC.");
        File.WriteAllText("Week09/README.md", readme);
    }

    private static void CopyDirectory(string source, string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (string file in Directory.GetFiles(source)) File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), true);
        foreach (string folder in Directory.GetDirectories(source)) CopyDirectory(folder, Path.Combine(destination, Path.GetFileName(folder)));
    }
    private static string Argument(string key, string fallback)
    {
        string[] args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, key);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
    }
    private static async Task<string> ReadSharedText(string path)
    {
        DateTime deadline = DateTime.UtcNow.AddSeconds(15);
        while (true)
        {
            try
            {
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var reader = new StreamReader(stream)) return reader.ReadToEnd();
            }
            catch (IOException) { if (DateTime.UtcNow >= deadline) throw; await Task.Delay(200); }
        }
    }
    private static string Quote(string value) => "\"" + value + "\"";
}
#endif
