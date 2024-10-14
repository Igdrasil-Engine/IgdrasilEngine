using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Writer.Stream;

[Node("Stream/Writer")]
public class CreateStreamWriter : BuildNode
{
    [Port(PortType.Input)]
    private System.IO.Stream Stream;
    
    [Port(PortType.Output)]
    private StreamWriter Writer;
    
    
    public override void Execute()
    {
        Writer = new StreamWriter(Stream);
    }

    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}