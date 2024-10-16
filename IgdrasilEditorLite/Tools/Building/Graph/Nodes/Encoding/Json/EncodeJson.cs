using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.IO;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Json;

[Node("Encoding/Json", "Encode Json")]
public class EncodeJson : BuildNode
{
    [Port(PortType.Input)]
    private JsonNode Node;
    
    [Port(PortType.Input), ShowInInspector]
    private bool PrettyPrint;
    
    [Port(PortType.Output)]
    private string Result;

    public override void Execute()
    {
        Result = Node.ToJsonString(new JsonSerializerOptions
        {
            TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = PrettyPrint
        });
    }

    public override byte[] Serialize() => [(byte)(PrettyPrint ? 1 : 0)];

    public override void Deserialize(byte[] data) => PrettyPrint = data[0] != 0;
}