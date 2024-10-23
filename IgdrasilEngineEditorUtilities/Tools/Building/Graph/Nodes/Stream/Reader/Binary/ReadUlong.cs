using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Reader.Binary;

[Node("Stream/Reader/Binary")]
public class ReadUlong : BuildNode
{
    
    [Port(PortType.Input)]
    private BinaryReader Reader;
    
    [Port(PortType.Output)]
    private ulong Value;
    
    
    public override void Execute() => Value = Reader.ReadUInt64();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}