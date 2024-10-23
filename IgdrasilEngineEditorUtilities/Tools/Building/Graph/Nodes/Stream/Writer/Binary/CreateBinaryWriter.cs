using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Writer.Binary;

[Node("Stream/Writer")]
public class CreateBinaryWriter : BuildNode
{
    [Port(PortType.Input)]
    private System.IO.Stream Stream;
    
    [Port(PortType.Output)]
    private BinaryWriter Writer;
    
    
    public override void Execute()
    {
        Writer = new BinaryWriter(Stream);
    }

    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}