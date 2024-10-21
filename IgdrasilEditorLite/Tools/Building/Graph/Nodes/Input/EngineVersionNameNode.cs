using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Input;

[Node("Input", "Engine Version Name")]
public class EngineVersionNameNode : BuildNode
{
    
    [Port(PortType.Output), ShowInInspector(false)]
    private string? Version => ProjectManager.EngineVersion?.Name;

    public override void Execute() {}
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) { }
}