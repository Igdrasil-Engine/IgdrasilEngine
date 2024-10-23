using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Reader.Binary;

[Node("Stream/Reader/Binary")]
public class ReadDecimal : BuildNode
{
    
    [Port(PortType.Input)]
    private BinaryReader Reader;
    
    [Port(PortType.Output)]
    private decimal Value;
    
    
    public override void Execute() => Value = Reader.ReadDecimal();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}