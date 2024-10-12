using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Reader;

[Node("Stream/Reader", "Read To End")]
public class ReadToEnd : IBuildNode
{
    
    [Port(PortType.Input, "Reader")]
    public StreamReader Input;
    
    [Port(PortType.Output, "Reader")]
    public StreamReader Output => Input;
    
    [Port(PortType.Output)]
    public string? Text;
    
    
    public override void Execute() => Text = Input.ReadToEnd();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}