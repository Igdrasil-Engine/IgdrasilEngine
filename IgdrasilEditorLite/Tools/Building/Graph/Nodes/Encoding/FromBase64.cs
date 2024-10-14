using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding;

[Node("Encoding", "From Base64")]
public class FromBase64 : BuildNode
{
    [Port(PortType.Input, "Base64"), ShowInInspector]
    public string Base64;
    
    [Port(PortType.Output)]
    public byte[] Data;

    
    
    public override void Execute() =>
        Data = Convert.FromBase64String(Base64);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}