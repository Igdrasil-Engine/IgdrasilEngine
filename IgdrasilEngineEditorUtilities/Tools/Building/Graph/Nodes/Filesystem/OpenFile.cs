using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Filesystem;


[Node("Filesystem")]
public class OpenFile : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    private string Path = "";
    [ShowInInspector]
    private FileMode Mode = FileMode.Create;
    
    [Port(PortType.Output)]
    private System.IO.Stream Stream;

    public override void Execute()
    {
        Stream = File.Open(Path, Mode);
    }
    public override byte[] Serialize() => System.Text.Encoding.UTF8.GetBytes(Path);
    public override void Deserialize(byte[] data) => Path = System.Text.Encoding.UTF8.GetString(data);
}