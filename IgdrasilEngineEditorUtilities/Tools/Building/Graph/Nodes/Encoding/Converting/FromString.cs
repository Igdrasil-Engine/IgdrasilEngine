using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Converting;

[Node("Encoding/Convert")]
public class FromString : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    public string String;
    
    [Port(PortType.Output)]
    public byte[] Data;

    
    
    public override void Execute() =>
        Data = System.Text.Encoding.UTF8.GetBytes(String);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}