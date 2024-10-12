using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes;

[Node("", "Wait")]
public class Wait : IBuildNode
{
    [Port(PortType.Input)]
    public dynamic Input;
    [Port(PortType.Input)]
    public dynamic Control;
    
    [Port(PortType.Output)]
    public dynamic Output => Input;
    
    public override void Execute() { }
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) { }
}