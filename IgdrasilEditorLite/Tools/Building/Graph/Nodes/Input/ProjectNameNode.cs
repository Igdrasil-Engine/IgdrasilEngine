using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Input;

[Node("Input", "Project Name")]
public class ProjectNameNode : IBuildNode
{
    [Port(PortType.Output, "string"), ShowInInspector(false)]
    public string? Name => ProjectManager.Name;
    
    public override void Execute() {}
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) { }
}