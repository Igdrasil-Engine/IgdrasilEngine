using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Writer;

[Node("Stream/Writer", "Dispose")]
public class DisposeWriter : BuildNode
{
    
    [Port(PortType.Input)]
    private StreamWriter Writer;
    public override void Execute()
    {
        Writer.Dispose();
    }

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) { }
}