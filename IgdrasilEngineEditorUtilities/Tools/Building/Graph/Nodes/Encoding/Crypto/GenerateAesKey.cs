using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Crypto;

[Node("Encoding/Encryption")]
public class GenerateAesKey : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    public int KeyBytes = 32;
    
    [Port(PortType.Output)]
    public byte[] Key;
    
    public override void Execute() =>
        Key = EncryptionHelper.AesGenerateKey(KeyBytes);


    public override byte[] Serialize() => BitConverter.GetBytes(KeyBytes);

    public override void Deserialize(byte[] data) => KeyBytes = BitConverter.ToInt32(data, 0);
}