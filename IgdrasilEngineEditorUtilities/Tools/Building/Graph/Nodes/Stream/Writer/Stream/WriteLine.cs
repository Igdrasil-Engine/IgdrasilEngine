using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Writer.Stream;

[Node("Stream/Writer/Stream", "Write Line")]
public class WriteLine : BuildNode
{
    [Port(PortType.Input)]
    private StreamWriter Writer;
    
    [Port(PortType.Input), ShowInInspector]
    private string Text = ""; 
    
    
    public override void Execute() => Writer.WriteLine(Text);
    public override byte[] Serialize() => System.Text.Encoding.UTF8.GetBytes(Text);
    public override void Deserialize(byte[] data) => Text = System.Text.Encoding.UTF8.GetString(data);
}