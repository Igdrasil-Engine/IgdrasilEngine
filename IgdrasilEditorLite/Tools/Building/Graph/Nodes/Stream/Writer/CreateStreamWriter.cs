using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Writer;

[Node("Stream/Writer", "Create Writer")]
public class CreateStreamWriter : IBuildNode
{
    [Port(PortType.Input, "Stream")]
    public System.IO.Stream Input;
    
    [Port(PortType.Output, "Stream")]
    public System.IO.Stream Output => Input;
    
    [Port(PortType.Output)]
    public StreamWriter Writer;
    
    
    public override void Execute()
    {
        Writer = new StreamWriter(Input);
    }

    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}