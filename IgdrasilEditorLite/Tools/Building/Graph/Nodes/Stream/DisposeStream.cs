using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream;

[Node("Stream", "Dispose")]
public class DisposeStream : BuildNode
{
    
    [Port(PortType.Input)]
    private System.IO.Stream Stream;
    public override void Execute()
    {
        Stream.Dispose();
    }

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) { }
}