using System.IO;
using System.Text.Json.Nodes;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Yaml;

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