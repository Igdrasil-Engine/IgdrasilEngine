using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Stream.Reader.Binary;

[Node("Stream/Reader")]
public class CreateBinaryReader : BuildNode
{
    [Port(PortType.Input)]
    private System.IO.Stream Stream;
    
    [Port(PortType.Output)]
    private BinaryReader Reader;
    
    
    public override void Execute()
    {
        Reader = new BinaryReader(Stream);
    }

    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}