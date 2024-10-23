using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Yaml;

[Node("Encoding/Yaml", "Yaml Encoder")]
public class CreateYamlEncoder : BuildNode
{
    [Port(PortType.Output)]
    private YamlStream Encoder;
    
    public override void Execute()
    {
        Encoder = [];
    }

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}