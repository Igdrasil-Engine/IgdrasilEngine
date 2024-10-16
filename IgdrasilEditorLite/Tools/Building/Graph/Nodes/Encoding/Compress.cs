using System.IO.Compression;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding;

[Node("Encoding")]
public class Compress : BuildNode
{
    [ShowInInspector]
    private CompressionLevel CompressionLevel = CompressionLevel.Optimal;
    
    [Port(PortType.Input)]
    public byte[] Data;
    
    [Port(PortType.Output)]
    public byte[] CompressedData;

    
    
    public override void Execute() =>
        CompressedData = Compression.Compress(Data, CompressionLevel);

    public override byte[] Serialize() => [(byte)CompressionLevel];

    public override void Deserialize(byte[] data) => CompressionLevel = (CompressionLevel)data[0];
}