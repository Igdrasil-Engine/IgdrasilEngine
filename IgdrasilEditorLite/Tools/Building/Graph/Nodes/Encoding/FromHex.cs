using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding;

[Node("Encoding")]
public class FromHex : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    public string Hex;
    
    [Port(PortType.Output)]
    public byte[] Data;

    
    
    public override void Execute() =>
        Data = Convert.FromHexString(Hex);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}