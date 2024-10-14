using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Reader;

[Node("Stream/Reader", "Dispose")]
public class DisposeReader : BuildNode
{
    
    [Port(PortType.Input)]
    private StreamReader Reader;
    public override void Execute()
    {
        Reader.Dispose();
    }

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) { }
}