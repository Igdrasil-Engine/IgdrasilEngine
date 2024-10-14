using System.IO;
using System.Text.Json.Nodes;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Core.Tokens;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Yaml;

[Node("Encoding/Yaml", "Yaml Scalar Node")]
public class CreateYamlScalarNode : BuildNode
{
    [ShowInInspector] 
    private ScalarStyle Style = ScalarStyle.Any;
    
    [Port(PortType.Input), ShowInInspector] 
    private string? Value;
    
    [Port(PortType.Input), ShowInInspector] 
    private string? Anchor;
    
    [Port(PortType.Input), ShowInInspector] 
    private string? Tag;
    
    [Port(PortType.Output)]
    private YamlScalarNode Node;
    
    public override void Execute()
    {
        Node = new YamlScalarNode
        {
            Value = Value,
            Style = Style
        };
        if (!string.IsNullOrEmpty(Anchor)) Node.Anchor = new AnchorName(Anchor);
        if (!string.IsNullOrEmpty(Tag)) Node.Tag = new TagName(Tag);
    }

    public override byte[] Serialize()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write((int) Style);
        
        writer.Write(Value != null);
        if (Value != null) writer.Write(Value);
        
        writer.Write(Anchor != null);
        if (Anchor != null) writer.Write(Anchor);
        
        writer.Write(Tag != null);
        if (Tag != null) writer.Write(Tag);
        
        return stream.ToArray();
    }

    public override void Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        Style = (ScalarStyle) reader.ReadInt32();
        
        if (reader.ReadBoolean()) 
            Value = reader.ReadString();
        
        if (reader.ReadBoolean()) 
            Anchor = reader.ReadString();
        
        if (reader.ReadBoolean())
            Tag = reader.ReadString();
    }
}