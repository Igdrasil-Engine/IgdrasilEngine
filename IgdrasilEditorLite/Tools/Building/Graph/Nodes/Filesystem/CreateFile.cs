using System.Text;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Filesystem;


[Node("Filesystem", "Create File")]
public class CreateFile : IBuildNode
{
    [Port(PortType.Input, "string")]
    public string Path = "";
    
    [Port(PortType.Output, "file")]
    public string File = "";
    
    public override void Execute() { }
    public override byte[] Serialize() => Encoding.UTF8.GetBytes(Path);
    public override void Deserialize(byte[] data) => Path = Encoding.UTF8.GetString(data);
}