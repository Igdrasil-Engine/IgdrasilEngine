using System.IO.Compression;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding;

[Node("Encoding")]
public class Decompress : BuildNode
{
    [Port(PortType.Input)]
    public byte[] CompressedData;
    
    [Port(PortType.Output)]
    public byte[] Data;
    
    public override void Execute() =>
        Data = Compression.Decompress(CompressedData);

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}