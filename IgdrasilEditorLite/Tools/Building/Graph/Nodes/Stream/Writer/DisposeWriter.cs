using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Writer;

[Node("Stream/Writer", "Dispose")]
public class DisposeWriter : IBuildNode
{
    
    [Port(PortType.Input)]
    public StreamWriter Writer;
    public override void Execute()
    {
        Writer.Dispose();
    }

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) { }
}