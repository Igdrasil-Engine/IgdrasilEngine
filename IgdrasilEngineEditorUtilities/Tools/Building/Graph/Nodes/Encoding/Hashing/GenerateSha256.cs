using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Hashing;

[Node("Encoding/Hash", "SHA256")]
public class GenerateSha256 : BuildNode
{
    [Port(PortType.Input)]
    public dynamic Data;
    
    [Port(PortType.Output, "Hash")]
    public string Value;
    
    
    public override void Execute() =>
        Value = HashHelper.GenerateSha256(Data);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}