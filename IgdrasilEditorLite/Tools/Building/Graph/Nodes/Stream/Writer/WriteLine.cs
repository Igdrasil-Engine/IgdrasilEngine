using System.IO;
using System.Text;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream.Writer;

[Node("Stream/Writer", "Write Line")]
public class WriteLine : BuildNode
{
    
    [Port(PortType.Input, "Writer")]
    private StreamWriter Input;
    [Port(PortType.Input), ShowInInspector]
    private string Text = "";
    
    
    public override void Execute() => Input.WriteLine(Text);
    public override byte[] Serialize() => System.Text.Encoding.UTF8.GetBytes(Text);
    public override void Deserialize(byte[] data) => Text = System.Text.Encoding.UTF8.GetString(data);
}