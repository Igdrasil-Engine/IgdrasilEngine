using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Filesystem;

[Node("Filesystem")]
public class JoinPath : BuildNode
{
    [Port(PortType.Input, "Path 1"), ShowInInspector]
    private string Path1 = "";
    [Port(PortType.Input, "Path 2"), ShowInInspector]
    private string Path2 = "";
    
    [Port(PortType.Output)]
    private string Result => Path.Join(Path1, Path2);
    
    public override void Execute() { }

    public override byte[] Serialize()
    {
        using var ms = new MemoryStream();
        using var writer = new BinaryWriter(ms);
        writer.Write(Path1);
        writer.Write(Path2);
        return ms.ToArray();
    }

    public override void Deserialize(byte[] data)
    {
        using var ms = new MemoryStream(data);
        using var reader = new BinaryReader(ms);
        Path1 = reader.ReadString();
        Path2 = reader.ReadString();
    }
}