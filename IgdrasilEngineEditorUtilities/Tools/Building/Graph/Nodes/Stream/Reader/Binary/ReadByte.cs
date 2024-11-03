using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Reader.Binary;

[Node("Stream/Reader/Binary")]
public class ReadByte : BuildNode
{
    
    [Port(PortType.Input)]
    private BinaryReader Reader;
    
    [Port(PortType.Output)]
    private byte Value;
    
    
    public override void Execute() => Value = Reader.ReadByte();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}