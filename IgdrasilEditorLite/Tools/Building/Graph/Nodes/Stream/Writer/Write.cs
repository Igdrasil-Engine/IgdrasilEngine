using System.IO;
using System.Text;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Writer;

[Node("Stream/Writer", "Write")]
public class Write : IBuildNode
{
    
    [Port(PortType.Input, "Writer")]
    public StreamWriter Input;
    [Port(PortType.Input, "Writer"), ShowInInspector]
    public string Text = "";
    
    [Port(PortType.Output)]
    public StreamWriter Output => Input;
    
    
    public override void Execute() => Input.Write(Text);
    public override byte[] Serialize() => Encoding.UTF8.GetBytes(Text);
    public override void Deserialize(byte[] data) => Text = Encoding.UTF8.GetString(data);
}