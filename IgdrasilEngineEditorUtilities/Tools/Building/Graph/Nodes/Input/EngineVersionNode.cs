using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Input;

[Node("Input", "Engine Version")]
public class EngineVersionNode : BuildNode
{
    
    [Port(PortType.Output), ShowInInspector(false)]
    private string? Version => ProjectManager.EngineVersion?.Version;

    public override void Execute() {}
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) { }
}