using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.IO;
using YamlDotNet.Core.Events;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Property;

[Node("Encoding/Property", "Add Property")]
public class AddProperty : BuildNode
{
    [Port(PortType.Input, "Property Tree")]
    private PropertiesUtils.PropertyTree Input;
    
    [Port(PortType.Input), ShowInInspector]
    private string Path;
    
    [Port(PortType.Input), ShowInInspector]
    private string Value;

    public override void Execute() => Input.Add(Path, Value);
    
    public override byte[] Serialize()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(Path);
        writer.Write(Value);
        return stream.ToArray();
    }

    public override void Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        Path = reader.ReadString();
        Value = reader.ReadString();
    }
}