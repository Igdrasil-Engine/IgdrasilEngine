using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Hashing;

[Node("Encoding/Hash", "SHA384")]
public class GenerateSha384 : BuildNode
{
    [Port(PortType.Input)]
    public dynamic Data;
    
    [Port(PortType.Output, "Hash")]
    public string Value;
    
    
    public override void Execute() =>
        Value = HashHelper.GenerateSha384(Data);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}