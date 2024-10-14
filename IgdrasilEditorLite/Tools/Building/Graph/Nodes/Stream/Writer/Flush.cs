using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Writer;

[Node("Stream/Writer", "Flush")]
public class Flush : BuildNode
{
    
    [Port(PortType.Input, "Writer")]
    private StreamWriter Input;
    
    
    public override void Execute() => Input.Flush();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}