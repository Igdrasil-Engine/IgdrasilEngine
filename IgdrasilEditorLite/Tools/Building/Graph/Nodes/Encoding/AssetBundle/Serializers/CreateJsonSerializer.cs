using System.Text.Json.Nodes;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.AssetBundle.Serializers;

[Node("Encoding/Asset Bundle/Serializers", "Json Serializer")]
public class CreateJsonSerializer : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    private bool PrettyPrint;
    
    [Port(PortType.Output)]
    private IAssetBundleSerializer Serializer;
    
    public override void Execute() => Serializer = new AssetBundleJsonSerializer(PrettyPrint);
    public override byte[] Serialize() => [(byte)(PrettyPrint ? 1 : 0)];

    public override void Deserialize(byte[] data) => PrettyPrint = data[0] != 0;
}