using System.IO.Compression;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding;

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
        CompressedData = CompressionHelper.DeflateCompress(Data, CompressionLevel);

    public override byte[] Serialize() => [(byte)CompressionLevel];

    public override void Deserialize(byte[] data) => CompressionLevel = (CompressionLevel)data[0];
}