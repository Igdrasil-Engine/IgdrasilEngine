using System.IO;
using System.Text;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Filesystem;


[Node("Filesystem", "Delete File")]
public class DeleteFile : IBuildNode
{
    [Port(PortType.Input), ShowInInspector]
    public string Path = "";

    public override void Execute()
    {
        File.Delete(Path);
    }
    public override byte[] Serialize() => Encoding.UTF8.GetBytes(Path);
    public override void Deserialize(byte[] data) => Path = Encoding.UTF8.GetString(data);
}