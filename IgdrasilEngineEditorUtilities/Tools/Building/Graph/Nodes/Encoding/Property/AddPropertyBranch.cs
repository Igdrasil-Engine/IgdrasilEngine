using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Property;

[Node("Encoding/Property", "Add Tree Branch")]
public class AddPropertyBranch : BuildNode
{
    [Port(PortType.Input, "Property Tree")]
    private PropertiesUtils.PropertyTree Input;
    [Port(PortType.Input), ShowInInspector]
    private string Key;
    [Port(PortType.Input)]
    private PropertiesUtils.PropertyTree Branch;

    public override void Execute() => Input.AddBranch(Key, Branch);
    

    public override byte[] Serialize() => System.Text.Encoding.UTF8.GetBytes(Key);
    public override void Deserialize(byte[] data) => 
        Key = System.Text.Encoding.UTF8.GetString(data);
}