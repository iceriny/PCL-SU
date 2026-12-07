using System.Text.Json.Nodes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PCL.Core.Test.Minecraft;

[TestClass]
public sealed class MultiMCInstallTest
{
    [TestMethod]
    [DataRow("1.21.1", "21.1.267", true)]
    [DataRow("1.21.4", "21.4.150", false)]
    public void OnlyMinecraft1211ImportsBypassTheVersionList(string minecraft, string neoForge, bool usesPinnedMetadata)
    {
        var pack = JsonNode.Parse($$"""
            {"components":[
                {"uid":"net.minecraft","version":"{{minecraft}}"},
                {"uid":"net.neoforged","version":"{{neoForge}}"}
            ]}
            """)!.AsObject();

        var request = Modpack.CreateMmcInstallRequest("Example", "versions/Example", pack);

        Assert.AreEqual(minecraft, request.minecraftName);
        Assert.AreEqual(neoForge, request.neoForgeVersion);
        Assert.AreEqual("versions/Example", request.targetInstanceFolder);
        Assert.AreEqual(usesPinnedMetadata, !string.IsNullOrEmpty(request.minecraftJson));
        if (usesPinnedMetadata)
            StringAssert.EndsWith(request.minecraftJson, "/1.21.1.json");
    }
}
