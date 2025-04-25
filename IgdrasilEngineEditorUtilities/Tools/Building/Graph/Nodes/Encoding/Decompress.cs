using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding;

[Node("Encoding")]
public class Decompress : BuildNode
{
    [Port(PortType.Input)]
    public byte[] CompressedData;
    
    [Port(PortType.Output)]
    public byte[] Data;
    
    public override void Execute() =>
        Data = CompressionHelper.DeflateDecompress(CompressedData);

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}