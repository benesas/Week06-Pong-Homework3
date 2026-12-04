using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

[InitializeOnLoad]
public static class Week09Dependencies
{
    private static AddAndRemoveRequest _request;
    private const string Symbol = "WEEK09_EOS_READY";
    private static readonly string[] Names = { "com.playeveryware.eos" };
    private static readonly string[] Sources = {
        "file:../Assets/Week09/Packages/EOSPlugin-6.3.1.tgz"
    };

    static Week09Dependencies() { EditorApplication.delayCall += Check; }

    private static void Check()
    {
        if (EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var installed = UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages();
        if (!Names.All(name => installed.Any(p => p.name == name))) return;
        var target = NamedBuildTarget.Standalone;
        string defines = PlayerSettings.GetScriptingDefineSymbols(target);
        if (!defines.Split(';').Contains(Symbol))
        {
            PlayerSettings.SetScriptingDefineSymbols(target, defines + ";" + Symbol);
            SessionState.SetBool("Week09.PrepareAfterInstall", true);
        }
        else if (SessionState.GetBool("Week09.PrepareAfterInstall", false))
        {
            SessionState.SetBool("Week09.PrepareAfterInstall", false);
            typeof(Week09Setup).GetMethod("Prepare").Invoke(null, null);
        }
    }

    [MenuItem("Week09/Install EOS packages")]
    public static void Install()
    {
        if (_request != null) return;
        if (!System.IO.File.Exists("Assets/FishNet/Plugins/FishyEOS/FishyEOS.cs"))
            throw new InvalidOperationException("Reimport the complete Week09 package: the compatible FishyEOS source is missing.");
        System.IO.Directory.CreateDirectory("Assets/StreamingAssets");
        _request = Client.AddAndRemove(Sources);
        EditorApplication.update += Poll;
        Debug.Log("[Week09] Installing the bundled EOS Plugin from its pinned upstream revision. Compatible FishyEOS source is included under Assets/FishNet/Plugins/FishyEOS.");
    }

    private static void Poll()
    {
        if (_request == null || !_request.IsCompleted) return;
        bool success = _request.Status == StatusCode.Success;
        if (!success) Debug.LogError("[Week09] EOS package installation failed. Check Package Manager and Git LFS.");
        _request = null;
        EditorApplication.update -= Poll;
        if (success) EditorApplication.delayCall += Check;
    }
}
