using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Yaml;

[Node("Encoding/Yaml", "Encode Yaml")]
public class EncodeYaml : BuildNode
{
    [Port(PortType.Input)]
    private YamlStream Encoder;
    
    [Port(PortType.Input), ShowInInspector]
    private bool AssignAnchors;
    
    [Port(PortType.Output)]
    private string Result;

    public override void Execute()
    {
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream);
        Encoder.Save(writer, AssignAnchors);
        Result = System.Text.Encoding.UTF8.GetString(stream.ToArray());
    }

    public override byte[] Serialize() => [(byte)(AssignAnchors ? 1 : 0)];

    public override void Deserialize(byte[] data) => AssignAnchors = data[0] != 0;
}