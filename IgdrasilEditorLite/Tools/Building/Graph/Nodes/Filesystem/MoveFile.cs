using System.IO;
using System.Text;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Filesystem;


[Node("Filesystem", "Move")]
public class MoveFile : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    private string Source = "";
    
    [Port(PortType.Input), ShowInInspector]
    private string Destination = "";

    public override void Execute() => File.Move(Source, Destination);
    
    public override byte[] Serialize()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(Source);
        writer.Write(Destination);
        return stream.ToArray();
    }

    public override void Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        Source = reader.ReadString();
        Destination = reader.ReadString();
    }
}