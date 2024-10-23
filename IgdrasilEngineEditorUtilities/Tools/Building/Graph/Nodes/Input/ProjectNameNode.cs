using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Input;

[Node("Input", "Project Name")]
public class ProjectNameNode : BuildNode
{
    [Port(PortType.Output), ShowInInspector(false)]
    private string? Name => ProjectManager.Name;
    
    public override void Execute() {}
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) { }
}