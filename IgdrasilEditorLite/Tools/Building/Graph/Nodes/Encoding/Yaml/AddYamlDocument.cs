using System.Text.Json.Nodes;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Yaml;

[Node("Encoding/Yaml", "Add Yaml Document")]
public class AddYamlDocument : BuildNode
{
    [Port(PortType.Input, "Encoder")]
    private YamlStream Input;
    [Port(PortType.Input)]
    private YamlNode Node;
    
    public override void Execute() => Input.Add(new YamlDocument(Node));
    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}