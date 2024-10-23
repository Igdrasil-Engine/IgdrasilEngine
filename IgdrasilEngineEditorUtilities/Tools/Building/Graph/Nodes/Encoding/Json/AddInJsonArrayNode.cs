using System.Text.Json.Nodes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Json;

[Node("Encoding/Json", "Add In Json Array Node")]
public class AddInJsonArrayNode : BuildNode
{
    [Port(PortType.Input, "Array")]
    private JsonArray Input;
    [Port(PortType.Input)]
    private JsonNode? Value;
    
    public override void Execute() => Input.Add(Value);
    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}