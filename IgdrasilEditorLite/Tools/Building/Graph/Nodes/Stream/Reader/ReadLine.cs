using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Reader;

[Node("Stream/Reader", "Read Line")]
public class ReadLine : IBuildNode
{
    
    [Port(PortType.Input, "Reader")]
    public StreamReader Input;
    
    [Port(PortType.Output, "Reader")]
    public StreamReader Output => Input;
    
    [Port(PortType.Output)]
    public string? Text;
    
    
    public override void Execute() => Text = Input.ReadLine();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}