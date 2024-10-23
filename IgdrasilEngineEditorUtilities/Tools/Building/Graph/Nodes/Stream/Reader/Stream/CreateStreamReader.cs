using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Reader.Stream;

[Node("Stream/Reader")]
public class CreateStreamReader : BuildNode
{
    [Port(PortType.Input)]
    private System.IO.Stream Stream;
    
    [Port(PortType.Output)]
    private System.IO.StreamReader Reader;
    
    
    public override void Execute()
    {
        Reader = new System.IO.StreamReader(Stream);
    }

    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}