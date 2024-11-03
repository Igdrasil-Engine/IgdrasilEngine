using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.AssetBundle.Serializers;

[Node("Encoding/Asset Bundle/Serializers", "Yaml Serializer")]
public class CreateYamlSerializer : BuildNode
{
    [Port(PortType.Output)]
    private IAssetBundleSerializer Serializer;
    
    public override void Execute() => Serializer = new AssetBundleYamlSerializer();
    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}