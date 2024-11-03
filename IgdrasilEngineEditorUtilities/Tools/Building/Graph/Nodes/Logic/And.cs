using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Logic;

[Node("Logic")]
public class And : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    private bool A;
    [Port(PortType.Input), ShowInInspector]
    private bool B;
    
    [Port(PortType.Output)]
    private bool Result;
    public override void Execute()
    {
        Result = A && B;
    }

    public override byte[] Serialize()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(A);
        writer.Write(B);
        return stream.ToArray();
    }

    public override void Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        A = reader.ReadBoolean();
        B = reader.ReadBoolean();
    }
}