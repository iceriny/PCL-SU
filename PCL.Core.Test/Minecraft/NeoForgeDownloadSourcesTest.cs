using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCL.Core.Test.Network;

namespace PCL.Core.Test.Minecraft;

[TestClass]
[DoNotParallelize]
public sealed class NeoForgeDownloadSourcesTest
{
    [TestMethod]
    public void AddsNjuAfterExistingInstallerUrls()
    {
        var entry = new GameDownload.DlNeoForgeListEntry("21.1.267");
        const string artifact = "net/neoforged/neoforge/21.1.267/neoforge-21.1.267-installer.jar";

        CollectionAssert.AreEqual(
            new[]
            {
                $"https://bmclapi2.bangbang93.com/maven/{artifact}",
                $"https://maven.neoforged.net/releases/{artifact}",
                $"https://mirrors.nju.edu.cn/bmclapi/{artifact}"
            },
            entry.GetInstallerUrls());
    }

    [TestMethod]
    public void UsesNjuOnlyForLibrariesFromNeoForgeMaven()
    {
        DownloadTestEnvironment.EnsureInitialized();
        var gameFolder = Path.Combine(DownloadTestEnvironment.RootDirectory, Guid.NewGuid().ToString("N"))
                         + Path.DirectorySeparatorChar;
        const string artifact = "net/neoforged/neoforge/21.1.267/neoforge-21.1.267-universal.jar";
        var neoForge = new Libraries.McLibToken
        {
            OriginalName = "net.neoforged:neoforge:21.1.267:universal",
            LocalPath = Path.Combine(gameFolder, "libraries", "neo.jar"),
            Url = $"https://maven.neoforged.net/releases/{artifact}"
        };
        var otherLibrary = new Libraries.McLibToken
        {
            OriginalName = "org.example:other:1.0",
            LocalPath = Path.Combine(gameFolder, "libraries", "other.jar"),
            Url = "https://libraries.minecraft.net/org/example/other/1.0/other-1.0.jar"
        };

        var downloads = Libraries.McLibNetFilesFromTokens([neoForge, otherLibrary], gameFolder);

        Assert.AreEqual(2, downloads.Count);
        CollectionAssert.Contains(downloads[0].Urls, $"https://mirrors.nju.edu.cn/bmclapi/{artifact}");
        Assert.IsFalse(downloads[1].Urls.Any(url => url.StartsWith("https://mirrors.nju.edu.cn/", StringComparison.Ordinal)));
    }
}
