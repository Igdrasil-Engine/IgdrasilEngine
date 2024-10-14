using System.Text.Json.Nodes;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Yaml;

[Node("Encoding/Yaml", "Add In Yaml Mapping Node")]
public class AddInYamlMappingNode : BuildNode
{
    [Port(PortType.Input, "Mapping")]
    private YamlMappingNode Input;
    
    [Port(PortType.Input)]
    private YamlNode Key;
    [Port(PortType.Input)]
    private YamlNode Value;
    
    public override void Execute() => Input.Add(Key, Value);
    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}