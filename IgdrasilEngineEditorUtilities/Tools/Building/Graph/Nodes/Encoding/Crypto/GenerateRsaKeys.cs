using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Crypto;

[Node("Encoding/Encryption")]
public class GenerateRsaKeys : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    public int KeySize = 512;
    
    [Port(PortType.Output)]
    public byte[] PrivateKey;
    [Port(PortType.Output)]
    public byte[] PublicKey;
    
    public override void Execute() =>
        EncryptionHelper.RsaGenerateKeys(out PrivateKey, out PublicKey, KeySize);


    public override byte[] Serialize() => BitConverter.GetBytes(KeySize);

    public override void Deserialize(byte[] data) => KeySize = BitConverter.ToInt32(data, 0);
}