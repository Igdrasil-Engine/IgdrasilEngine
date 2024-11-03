using IgdrasilEngine.Engine.IO;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Property;

[Node("Encoding/Property", "Encode Property Tree")]
public class EncodeProperty : BuildNode
{
    [Port(PortType.Input, "Property Tree")]
    private PropertiesUtils.PropertyTree PropertyTree;
    
    [Port(PortType.Output)]
    private string Result;
    
    public override void Execute()
    {
        Result = PropertiesUtils.Serialize(PropertyTree);
    }

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) { }
}