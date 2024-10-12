using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using Microsoft.Build.Evaluation;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Input;

[Node("Input", "Project")]
public class ProjectNode : IBuildNode
{
    [Port(PortType.Output, "Project"), ShowInInspector(false)]
    public Project? Project => ProjectManager.Project;
    
    public override void Execute() {}
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) { }
}