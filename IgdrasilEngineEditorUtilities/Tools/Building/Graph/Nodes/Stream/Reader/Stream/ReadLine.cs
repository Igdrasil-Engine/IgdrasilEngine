using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Reader.Stream;

[Node("Stream/Reader/Stream")]
public class ReadLine : BuildNode
{
    
    [Port(PortType.Input)]
    private System.IO.StreamReader Reader;
    
    [Port(PortType.Output)]
    private string? Text;
    
    
    public override void Execute() => Text = Reader.ReadLine();
    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}