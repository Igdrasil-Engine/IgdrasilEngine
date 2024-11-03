using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Writer.Binary;

[Node("Stream/Writer", "Flush")]
public class Flush : BuildNode
{
    [Port(PortType.Input)]
    private BinaryWriter Writer;
    
    
    public override void Execute() => Writer.Flush();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}