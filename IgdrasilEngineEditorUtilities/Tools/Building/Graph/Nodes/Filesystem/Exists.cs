using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Filesystem;


[Node("Filesystem")]
public class Exists : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    private string Path = "";
    
    [Port(PortType.Output)]
    private bool IsExists;

    public override void Execute() =>
        IsExists = System.IO.Path.Exists(Path);
    
    public override byte[] Serialize() => System.Text.Encoding.UTF8.GetBytes(Path);
    public override void Deserialize(byte[] data) => Path = System.Text.Encoding.UTF8.GetString(data);
}