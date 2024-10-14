using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Input;

[Node("Input", "Project Property")]
public class PropertyNode : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    private string Key;
    
    [Port(PortType.Output)]
    private string? Value;

    public override void Execute()
    {
        Value = ProjectManager.Project?.GetPropertyValue(Key);
    }
    public override byte[] Serialize() => System.Text.Encoding.UTF8.GetBytes(Key);
    public override void Deserialize(byte[] data) => 
        Key = System.Text.Encoding.UTF8.GetString(data);
}