using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Reader.Binary;

[Node("Stream/Reader/Binary")]
public class ReadShort : BuildNode
{
    
    [Port(PortType.Input)]
    private BinaryReader Reader;
    
    [Port(PortType.Output)]
    private short Value;
    
    
    public override void Execute() => Value = Reader.ReadInt16();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}