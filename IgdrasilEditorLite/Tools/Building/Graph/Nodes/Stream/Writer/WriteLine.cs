using System.IO;
using System.Text;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Writer;

[Node("Stream/Writer", "Write Line")]
public class WriteLine : IBuildNode
{
    
    [Port(PortType.Input, "Writer")]
    public StreamWriter Input;
    [Port(PortType.Input), ShowInInspector]
    public string Text = "";
    
    [Port(PortType.Output)]
    public StreamWriter Output => Input;
    
    
    public override void Execute() => Input.WriteLine(Text);
    public override byte[] Serialize() => Encoding.UTF8.GetBytes(Text);
    public override void Deserialize(byte[] data) => Text = Encoding.UTF8.GetString(data);
}