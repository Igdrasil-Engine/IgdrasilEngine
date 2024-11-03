using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Reader.Binary;

[Node("Stream/Reader/Binary")]
public class ReadBoolean : BuildNode
{
    
    [Port(PortType.Input)]
    private BinaryReader Reader;
    
    [Port(PortType.Output)]
    private bool Value;
    
    
    public override void Execute() => Value = Reader.ReadBoolean();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}