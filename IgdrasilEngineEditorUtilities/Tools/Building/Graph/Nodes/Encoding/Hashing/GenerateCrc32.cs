using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Hashing;

[Node("Encoding/Hash", "CRC32")]
public class GenerateCrc32 : BuildNode
{
    [Port(PortType.Input)]
    public dynamic Data;
    
    [Port(PortType.Output, "Checksum")]
    public uint Value;
    
    public override void Execute() =>
        Value = HashHelper.GenerateCrc32(Data);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}