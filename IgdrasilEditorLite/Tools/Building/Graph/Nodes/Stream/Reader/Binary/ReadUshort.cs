using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Reader.Binary;

[Node("Stream/Reader/Binary")]
public class ReadUshort : BuildNode
{
    
    [Port(PortType.Input)]
    private BinaryReader Reader;
    
    [Port(PortType.Output)]
    private ushort Value;
    
    
    public override void Execute() => Value = Reader.ReadUInt16();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}