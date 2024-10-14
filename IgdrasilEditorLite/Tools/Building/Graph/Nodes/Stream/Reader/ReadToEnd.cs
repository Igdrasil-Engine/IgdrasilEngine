using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Reader;

[Node("Stream/Reader", "Read To End")]
public class ReadToEnd : BuildNode
{
    
    [Port(PortType.Input, "Reader")]
    private StreamReader Input;
    
    [Port(PortType.Output)]
    private string? Text;
    
    
    public override void Execute() => Text = Input.ReadToEnd();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}