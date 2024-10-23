using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Converting;

[Node("Encoding/Convert")]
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