using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Converting;

[Node("Encoding/Convert", "From Base64")]
public class FromBase64 : BuildNode
{
    [Port(PortType.Input, "Base64"), ShowInInspector]
    public string Base64;
    
    [Port(PortType.Output)]
    public byte[] Data;

    
    
    public override void Execute() =>
        Data = System.Convert.FromBase64String(Base64);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}