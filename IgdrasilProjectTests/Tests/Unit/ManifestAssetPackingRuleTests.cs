using IgdrasilEngine.Editor.Tools;
using YamlDotNet.RepresentationModel;
namespace IgdrasilProjectTests.Tests.Unit;
[TestFixture]
public class ManifestAssetPackingRuleTests
{
    [TestCase("Content"), TestCase("Type")]
    public void MissingOptionalMetadataDoesNotMatchOrThrow(string key)
    {
        var rule = key == "Content" ? new ManifestAssetPackingRule("selected", content:"Scene")
            : new ManifestAssetPackingRule("selected", assetType:"Image");
        var context = Context(new YamlMappingNode());
        Assert.That(rule.PackTo(context,"root",Array.Empty<string>()),Is.EqualTo("root"));
    }
    [Test]
    public void MatchingContentSelectsBundleAndNonScalarContentDoesNotMatch()
    {
        var properties = new YamlMappingNode {{"Content","Scene"}};
        var rule = new ManifestAssetPackingRule("scenes",content:"scene");
        Assert.That(rule.PackTo(Context(properties),"root",Array.Empty<string>()),Is.EqualTo("scenes"));
        properties.Children[new YamlScalarNode("Content")] = new YamlSequenceNode("Scene");
        Assert.That(rule.PackTo(Context(properties),"root",Array.Empty<string>()),Is.EqualTo("root"));
    }
    private static AssetPackingContext Context(YamlMappingNode properties) => new()
    {
        Guid=Guid.NewGuid(),SourcePath="Stone1.fbx",RelativePath="Meshes/Stone1.fbx",
        Name="Stone1",Asset=new byte[]{1},Properties=properties
    };
}
