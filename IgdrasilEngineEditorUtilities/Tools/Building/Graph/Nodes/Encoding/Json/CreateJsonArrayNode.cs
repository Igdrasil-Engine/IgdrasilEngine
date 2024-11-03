using System.Text.Json.Nodes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Json;

[Node("Encoding/Json", "Json Array Node")]
public class CreateJsonArrayNode : BuildNode
{
    
    [Port(PortType.Output)]
    private JsonArray Node;



    public override void Execute() => Node = [];
    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}