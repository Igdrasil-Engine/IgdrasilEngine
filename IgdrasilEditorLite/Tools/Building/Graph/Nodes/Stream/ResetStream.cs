using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Stream;

[Node("Stream", "Reset")]
public class ResetStream : IBuildNode
{
    [Port(PortType.Input)]
    public System.IO.Stream Input;
    
    [Port(PortType.Output)]
    public System.IO.Stream Output => Input;
    
    
    public override void Execute() => Input.Position = 0;
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}