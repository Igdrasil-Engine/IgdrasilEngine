using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Hashing;

[Node("Encoding/Hash", "CRC16")]
public class GenerateCrc16 : BuildNode
{
    [Port(PortType.Input)]
    public dynamic Data;
    
    [Port(PortType.Output, "Checksum")]
    public ushort Value;
    
    public override void Execute() =>
        Value = HashHelper.GenerateCrc16(Data);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}