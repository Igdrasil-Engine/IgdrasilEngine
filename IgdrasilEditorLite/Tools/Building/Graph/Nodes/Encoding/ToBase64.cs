using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding;

[Node("Encoding", "To Base64")]
public class ToBase64 : BuildNode
{
    [Port(PortType.Input)]
    public byte[] Data;
    
    [Port(PortType.Output, "Base64")]
    public string Base64;

    
    
    public override void Execute() =>
        Base64 = Convert.ToBase64String(Data);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}