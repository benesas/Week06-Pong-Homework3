using System;
using System.IO;
using System.Linq;
using FishNet.Managing;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
#if WEEK09_EOS_READY
using FishNet.Transporting.FishyEOSPlugin;
#endif

public static class Week09Setup
{
    [MenuItem("Week09/Prepare P2P project")]
    public static void Prepare()
    {
#if WEEK09_EOS_READY
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Pong.unity");
        var manager = UnityEngine.Object.FindFirstObjectByType<NetworkManager>();
        if (manager == null) throw new InvalidOperationException("NetworkManager missing.");
        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(manager.gameObject);
        FishyEOS transport = manager.GetComponent<FishyEOS>();
        if (transport == null) transport = manager.gameObject.AddComponent<FishyEOS>();
        transport.SocketName = "FishyEOS";
        var so = new SerializedObject(transport);
        so.FindProperty("autoAuthenticate").boolValue = true;
        so.FindProperty("remoteServerProductUserId").stringValue = "";
        so.ApplyModifiedPropertiesWithoutUndo();
        var transportManager = manager.GetComponent<FishNet.Managing.Transporting.TransportManager>();
        if (transportManager == null) transportManager = manager.gameObject.AddComponent<FishNet.Managing.Transporting.TransportManager>();
        transportManager.Transport = transport;
        ServerBootstrap bootstrap = manager.GetComponent<ServerBootstrap>();
        if (bootstrap != null) bootstrap.enabled = false;
        if (UnityEngine.Object.FindObjectsByType<PlayEveryWare.EpicOnlineServices.EOSManager>(FindObjectsSortMode.None).Length != 0)
            throw new InvalidOperationException("Remove the manually added EOSManager. FishyEOS creates it at runtime.");
        PlayerSettings.productName = "Week09 Pong P2P";
        PlayerSettings.runInBackground = true;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 800;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Pong.unity", true) };
        EditorUtility.SetDirty(transport);
        EditorUtility.SetDirty(transportManager);
        if (bootstrap != null) EditorUtility.SetDirty(bootstrap);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("[Week09] Scene configured: FishyEOS active, SocketName FishyEOS, Auto Authenticate on, no scene EOSManager.");
#else
        throw new InvalidOperationException("First select Week09 > Install EOS packages and wait for compilation.");
#endif
    }

    [MenuItem("Week09/Validate local EOS configuration")]
    public static void ValidateLocalConfiguration()
    {
#if WEEK09_EOS_READY
        bool ready = Week09EosConfiguration.IsReady(out string reason);
        Debug.Log("[Week09] Local configuration present: " + ready + ". " + reason);
#else
        Debug.LogWarning("[Week09] Install EOS packages first.");
#endif
    }

    [MenuItem("Week09/Build Windows P2P player")]
    public static void Build()
    {
        Prepare();
        string path = GetArgument("-week09-build-output", "Builds/Windows/PongP2P.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { "Assets/Scenes/Pong.unity" }, locationPathName = path,
            target = BuildTarget.StandaloneWindows64, options = BuildOptions.Development
        });
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new Exception("P2P build failed: " + report.summary.result);
        Debug.Log("[Week09] Windows P2P build succeeded.");
    }

    [MenuItem("Week09/Export public unitypackage (no EOS credentials)")]
    public static void Export()
    {
        AssetDatabase.Refresh();
        string path = GetArgument("-week09-package-output", "Week09_Pong_P2P.unitypackage");
        string[] files = Directory.GetFiles("Assets", "*", SearchOption.AllDirectories)
            .Select(p => p.Replace('\\', '/'))
            .Where(p => !p.EndsWith(".meta") && !p.Split('/').Any(part => part.EndsWith("~")) && !p.StartsWith("Assets/StreamingAssets/EOS/", StringComparison.OrdinalIgnoreCase)
                && !p.StartsWith("Assets/Resources/EOS/", StringComparison.OrdinalIgnoreCase)).ToArray();
        AssetDatabase.ExportPackage(files, Path.GetFullPath(path), ExportPackageOptions.Default);
        Debug.Log("[Week09] Public package exported without local EOS configuration.");
    }

    private static string GetArgument(string name, string fallback)
    {
        string[] args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, name);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
    }
}
