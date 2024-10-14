using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Reader;

[Node("Stream/Reader", "Read Line")]
public class ReadLine : BuildNode
{
    
    [Port(PortType.Input, "Reader")]
    private StreamReader Input;
    
    [Port(PortType.Output)]
    private string? Text;
    
    
    public override void Execute() => Text = Input.ReadLine();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}