using System.Text.Json.Nodes;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Json;

[Node("Encoding/Json", "Add In Json Object Node")]
public class AddInJsonObjectNode : BuildNode
{
    [Port(PortType.Input, "Object")]
    private JsonObject Input;
    
    [Port(PortType.Input), ShowInInspector]
    private string Key;
    
    [Port(PortType.Input)]
    private JsonNode? Value;
    
    public override void Execute() => Input.Add(Key, Value);
    public override byte[] Serialize() => System.Text.Encoding.UTF8.GetBytes(Key);

    public override void Deserialize(byte[] data) => Key = System.Text.Encoding.UTF8.GetString(data);
}