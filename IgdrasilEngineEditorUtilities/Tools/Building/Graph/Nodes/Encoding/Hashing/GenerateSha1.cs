using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Hashing;

[Node("Encoding/Hash", "SHA1")]
public class GenerateSha1 : BuildNode
{
    [Port(PortType.Input)]
    public dynamic Data;
    
    [Port(PortType.Output, "Hash")]
    public string Value;
    
    
    public override void Execute() =>
        Value = HashHelper.GenerateSha1(Data);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}