using System.IO;
using System.Text;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Filesystem;


[Node("Filesystem", "Open File")]
public class OpenFile : IBuildNode
{
    [Port(PortType.Input), ShowInInspector]
    public string Path = "";
    [ShowInInspector]
    public FileMode Mode = FileMode.Create;
    
    [Port(PortType.Output)]
    public System.IO.Stream Stream;

    public override void Execute()
    {
        Stream = File.Open(Path, Mode);
    }
    public override byte[] Serialize() => Encoding.UTF8.GetBytes(Path);
    public override void Deserialize(byte[] data) => Path = Encoding.UTF8.GetString(data);
}