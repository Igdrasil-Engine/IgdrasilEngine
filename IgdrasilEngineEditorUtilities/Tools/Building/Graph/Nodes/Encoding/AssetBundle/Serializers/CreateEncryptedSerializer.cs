using System.IO.Compression;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.AssetBundle.Serializers;

[Node("Encoding/Asset Bundle/Serializers", "Encrypting Serializer")]
public class CreateEncryptedSerializer : BuildNode
{
    [ShowInInspector]
    private CompressionLevel CompressionLevel = CompressionLevel.Optimal;
    [Port(PortType.Input)]
    private byte[] Key;
    [Port(PortType.Input)]
    private byte[] IV;
    
    [Port(PortType.Output)]
    private IAssetBundleSerializer Serializer;
    public override void Execute() => Serializer = new AssetBundleEncryptedSerializer(CompressionLevel, Key, IV);
    public override byte[] Serialize() => [(byte)CompressionLevel];

    public override void Deserialize(byte[] data) => CompressionLevel = (CompressionLevel)data[0];
}