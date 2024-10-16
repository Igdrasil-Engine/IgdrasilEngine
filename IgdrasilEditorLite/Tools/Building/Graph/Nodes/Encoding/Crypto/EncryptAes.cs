using System.IO;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Crypto;

[Node("Encoding/Encryption")]
public class EncryptAes : BuildNode
{
    [Port(PortType.Input)] 
    public byte[] Data;
    [Port(PortType.Input)] 
    public byte[] Key;
    [Port(PortType.Input)] 
    public byte[] IV;
    
    [Port(PortType.Output)]
    public byte[] EncryptedData;
    
    public override void Execute() =>
        EncryptedData = Encryption.AesEncrypt(Data, Key, IV);


    public override byte[] Serialize() => [];
    public override void Deserialize(byte[] data) {}
}