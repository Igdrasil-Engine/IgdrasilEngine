using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Writer.Binary;

[Node("Stream/Writer", "Write")]
public class Write : BuildNode
{
    [Port(PortType.Input)]
    private BinaryWriter Writer;
    
    [Port(PortType.Input)]
    private dynamic Data; 
    
    public override void Execute() => Writer.Write(Data);
    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) { }
}