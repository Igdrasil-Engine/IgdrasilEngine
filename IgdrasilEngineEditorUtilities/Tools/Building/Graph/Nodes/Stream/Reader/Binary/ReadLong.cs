using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Reader.Binary;

[Node("Stream/Reader/Binary")]
public class ReadLong : BuildNode
{
    
    [Port(PortType.Input)]
    private BinaryReader Reader;
    
    [Port(PortType.Output)]
    private long Value;
    
    
    public override void Execute() => Value = Reader.ReadInt64();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}