using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Crypto;

[Node("Encoding/Encryption")]
public class DecryptAes : BuildNode
{
    [Port(PortType.Input)] 
    public byte[] EncryptedData;
    [Port(PortType.Input)] 
    public byte[] Key;
    [Port(PortType.Input)] 
    public byte[] IV;
    
    [Port(PortType.Output)]
    public byte[] Data;
    
    public override void Execute() =>
        Data = Encryption.AesDecrypt(EncryptedData, Key, IV);


    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}