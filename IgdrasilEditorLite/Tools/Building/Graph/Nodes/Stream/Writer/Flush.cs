using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Writer;

[Node("Stream/Writer", "Flush")]
public class Flush : IBuildNode
{
    
    [Port(PortType.Input, "Writer")]
    public StreamWriter Input;
    
    [Port(PortType.Output, "Writer")]
    public StreamWriter Output => Input;
    
    
    public override void Execute() => Input.Flush();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}