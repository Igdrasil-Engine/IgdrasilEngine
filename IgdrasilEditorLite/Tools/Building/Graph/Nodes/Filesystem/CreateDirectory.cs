using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using OSVersionExtension;
using OperatingSystem = OSVersionExtension.OperatingSystem;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Filesystem;


[Node("Filesystem", "Create Directory")]
public class CreateDirectory : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    private string Path = "";
    
    [ShowInInspector]
    private UnixFileMode Mode = UnixFileMode.None;

    [Port(PortType.Output)]
    private DirectoryInfo Info;
    
    public override void Execute()
    {
        try {
            Info = Directory.CreateDirectory(Path, Mode);
        }catch {
            Info = Directory.CreateDirectory(Path);
        }
    }

    public override byte[] Serialize()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(Path);
        writer.Write((int) Mode);
        return stream.ToArray();
    }

    public override void Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        Path = reader.ReadString();
        Mode = (UnixFileMode)reader.ReadInt32();
    }
}