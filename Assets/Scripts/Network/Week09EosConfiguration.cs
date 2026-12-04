#if WEEK09_EOS_READY
using System;
using System.IO;
using PlayEveryWare.EpicOnlineServices;
using UnityEngine;

public static class Week09EosConfiguration
{
    public static bool IsReady(out string reason)
    {
        reason = "EOS configuration is missing. Open EOS Plugin > EOS Configuration and enter your Epic product settings locally.";
        string directory = Path.Combine(Application.streamingAssetsPath, "EOS");
        if (!Directory.Exists(directory) || Directory.GetFiles(directory, "*.json").Length == 0) return false;
        try
        {
            ProductConfig product = Config.Get<ProductConfig>();
            PlatformConfig platform = PlatformManager.GetPlatformConfig();
            if (product == null || product.ProductId == Guid.Empty || string.IsNullOrWhiteSpace(product.ProductName) || string.IsNullOrWhiteSpace(product.ProductVersion)) return false;
            if (platform == null || platform.clientCredentials == null || string.IsNullOrWhiteSpace(platform.clientCredentials.ClientId) || string.IsNullOrWhiteSpace(platform.clientCredentials.ClientSecret)) return false;
            if (!platform.clientCredentials.IsEncryptionKeyValid()) return false;
            if (!platform.deployment.IsComplete || !platform.clientCredentials.IsComplete) return false;
            reason = "Local EOS configuration is present. Epic authentication has not yet been verified.";
            return true;
        }
        catch (Exception)
        {
            reason = "Local EOS configuration is incomplete or invalid. Check Product, Client and platform deployment in EOS Configuration.";
            return false;
        }
    }
}

#endif
