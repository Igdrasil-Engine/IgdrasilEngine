using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.AssetBundle.Serializers;

[Node("Encoding/Asset Bundle/Serializers", "Xml Serializer")]
public class CreateXmlSerializer : BuildNode
{
    [Port(PortType.Output)]
    private IAssetBundleSerializer Serializer;
    
    public override void Execute() => Serializer = new AssetBundleXmlSerializer();
    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}