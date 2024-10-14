using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Reader;

[Node("Stream/Reader", "Create Reader")]
public class CreateStreamReader : BuildNode
{
    [Port(PortType.Input, "Stream")]
    private System.IO.Stream Input;
    
    [Port(PortType.Output, "Stream")]
    private System.IO.Stream Output => Input;
    
    [Port(PortType.Output)]
    private StreamReader Reader;
    
    
    public override void Execute()
    {
        Reader = new StreamReader(Input);
    }

    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}