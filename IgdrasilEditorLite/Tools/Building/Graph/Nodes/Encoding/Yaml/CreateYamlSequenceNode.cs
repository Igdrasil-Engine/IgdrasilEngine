using System.IO;
using System.Text.Json.Nodes;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Yaml;

[Node("Encoding/Yaml", "Yaml Sequence Node")]
public class CreateYamlSequenceNode : BuildNode
{
    [ShowInInspector] 
    private SequenceStyle Style = SequenceStyle.Any;
    
    [Port(PortType.Input), ShowInInspector] 
    private string Anchor;
    
    [Port(PortType.Input), ShowInInspector] 
    private string Tag;
    
    [Port(PortType.Output)]
    private YamlSequenceNode Node;
    
    public override void Execute()
    {
        Node = [];
        Node.Style = Style;
        if (Anchor != "") Node.Anchor = new AnchorName(Anchor);
        if (Tag != "") Node.Tag = new TagName(Tag);
    }

    public override byte[] Serialize()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write((int) Style);
        writer.Write(Anchor);
        writer.Write(Tag);
        return stream.ToArray();
    }

    public override void Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        Style = (SequenceStyle) reader.ReadInt32();
        Anchor = reader.ReadString();
        Tag = reader.ReadString();
    }
}