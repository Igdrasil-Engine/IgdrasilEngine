using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Converting;

[Node("Encoding/Convert")]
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