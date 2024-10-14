using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding;

[Node("Encoding")]
public class ToHex : BuildNode
{
    [Port(PortType.Input)]
    public byte[] Data;
    
    [Port(PortType.Output)]
    public string Hex;
    
    
    public override void Execute() =>
        Hex = Convert.ToHexString(Data);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}