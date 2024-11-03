using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Converting;

[Node("Encoding/Convert")]
public class ToString : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    public byte[] Data;
    
    [Port(PortType.Output)]
    public string String;

    
    
    public override void Execute() =>
        String = System.Text.Encoding.UTF8.GetString(Data);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}