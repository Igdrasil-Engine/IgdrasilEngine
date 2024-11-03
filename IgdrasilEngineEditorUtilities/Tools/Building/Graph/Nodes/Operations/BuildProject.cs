using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;
using Microsoft.Build.Framework;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Operations;

[Node("Operations", "Build Project")]
public class BuildProject : BuildNode
{
    [Port(PortType.Input)] 
    public List<ILogger> Loggers = [];
    
    public override void Execute()
    {
        if (ProjectManager.Project == null) return;
        ProjectManager.Project.IsBuildEnabled = true;
        ProjectManager.Project.Build(Loggers);
    }

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) { }
}