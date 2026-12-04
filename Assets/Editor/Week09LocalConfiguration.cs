#if WEEK09_EOS_READY
using System;
using System.IO;
using PlayEveryWare.EpicOnlineServices;
using UnityEditor;
using UnityEngine;

public static class Week09LocalConfiguration
{
    public static void ImportAndBuild()
    {
        ImportSecretFromClipboard();
        Week09Validation.Run();
        Week09Setup.Build();
    }

    [Serializable]
    private class PortalValues
    {
        public string productId, sandboxId, deploymentId, clientId;
    }

    public static void ImportSecretFromClipboard()
    {
        string secret = GUIUtility.systemCopyBuffer;
        GUIUtility.systemCopyBuffer = "";
        string path = "Assets/StreamingAssets/EOS/week09_import.local.json";
        try
        {
            if (!File.Exists(path)) throw new InvalidOperationException();
            PortalValues values = JsonUtility.FromJson<PortalValues>(File.ReadAllText(path));
            if (string.IsNullOrWhiteSpace(secret) || secret.Length < 16 || secret.Contains("\n") || secret == values.clientId || secret == values.productId || secret == values.sandboxId || secret == values.deploymentId)
                throw new InvalidOperationException();
            if (!Guid.TryParse(values.productId, out Guid productId) || !Guid.TryParse(values.deploymentId, out Guid deploymentId) || string.IsNullOrWhiteSpace(values.clientId)) throw new InvalidOperationException();
            SandboxId sandbox = new SandboxId { Value = values.sandboxId };
            if (!sandbox.IsValid()) throw new InvalidOperationException();
            ProductConfig product = Config.Get<ProductConfig>();
            if (product.ProductId != Guid.Empty && product.ProductId != productId)
                throw new InvalidOperationException();
            var credentials = new EOSClientCredentials(values.clientId, secret, EOSClientCredentials.GenerateEncryptionKey());
            var deployment = new Deployment { SandboxId = sandbox, DeploymentId = deploymentId };
            product.ProductName = "Pong-benesas";
            product.ProductVersion = "1.0";
            product.ProductId = productId;
            product.Clients.Add(credentials);
            product.Environments.AddDeployment(deployment);
            product.Write();
            PlatformConfig platform = PlatformManager.GetPlatformConfig();
            platform.clientCredentials = credentials;
            platform.deployment = deployment;
            platform.Write();
            File.Delete(path);
            AssetDatabase.Refresh();
            Debug.Log("[Week09] Local EOS configuration saved. Secret and encryption key were not printed. Clipboard cleared. Restart Play Mode before authenticating.");
        }
        catch (Exception)
        {
            throw new InvalidOperationException("Local EOS configuration import failed. Check the four local identifiers and copy the Client Secret again; no credential values have been logged.");
        }
        finally { secret = null; }
    }
}
#endif
