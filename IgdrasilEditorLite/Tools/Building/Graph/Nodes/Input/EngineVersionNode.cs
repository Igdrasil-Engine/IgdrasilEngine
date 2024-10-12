using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Input;

[Node("Input", "Engine Version")]
public class EngineVersionNode : IBuildNode
{
    
    [Port(PortType.Output, "string"), ShowInInspector(false)]
    public string? Version => ProjectManager.EngineVersion;

    public override void Execute() {}
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) { }
}