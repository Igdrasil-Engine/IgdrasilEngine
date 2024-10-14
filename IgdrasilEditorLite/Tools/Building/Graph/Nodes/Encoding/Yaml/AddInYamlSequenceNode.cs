using System.Text.Json.Nodes;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Yaml;

[Node("Encoding/Yaml", "Add In Yaml Sequence Node")]
public class AddInYamlSequenceNode : BuildNode
{
    [Port(PortType.Input, "Array")]
    private YamlSequenceNode Input;
    [Port(PortType.Input)]
    private YamlNode Value;
    
    public override void Execute() => Input.Add(Value);
    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}