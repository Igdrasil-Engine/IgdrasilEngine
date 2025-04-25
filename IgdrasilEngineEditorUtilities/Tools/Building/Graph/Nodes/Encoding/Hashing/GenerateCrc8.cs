using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Hashing;

[Node("Encoding/Hash", "CRC8")]
public class GenerateCrc8 : BuildNode
{
    [Port(PortType.Input)]
    public dynamic Data;
    
    [Port(PortType.Output, "Checksum")]
    public byte Value;
    
    public override void Execute() =>
        Value = HashHelper.GenerateCrc8(Data);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}