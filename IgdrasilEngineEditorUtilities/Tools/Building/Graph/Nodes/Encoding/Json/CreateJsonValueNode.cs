using System.Text.Json.Nodes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Json;

[Node("Encoding/Json", "Json Value Node")]
public class CreateJsonValueNode : BuildNode
{
    [Port(PortType.Input)]
    private object? Data;
    
    [Port(PortType.Output)]
    private JsonValue? Node;

    public override void Execute() => Node = JsonValue.Create(Data);
    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}