using System.Text.Json.Nodes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Json;

[Node("Encoding/Json", "Json Object Node")]
public class CreateJsonObjectNode : BuildNode
{
    
    [Port(PortType.Output)]
    private JsonObject Node;
    
    public override void Execute() => Node = new JsonObject();
    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}