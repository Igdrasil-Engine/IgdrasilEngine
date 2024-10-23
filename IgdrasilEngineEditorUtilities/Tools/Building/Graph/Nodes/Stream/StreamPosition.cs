using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream;

[Node("Stream", "Reset")]
public class StreamPosition : BuildNode
{
    [Port(PortType.Input)]
    private System.IO.Stream Input;
    [Port(PortType.Input), ShowInInspector]
    private int Position;
    
    
    public override void Execute() => Input.Position = Position;
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}