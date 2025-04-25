using System.Security.Cryptography;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Crypto;

[Node("Encoding/Encryption")]
public class DecryptRsa : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    public int KeySize = 512;
    
    [ShowInInspector]
    public RSAEncryptionPadding Padding = RSAEncryptionPadding.OaepSHA256;
    
    [Port(PortType.Input)] 
    public byte[] EncryptedData;
    [Port(PortType.Input)] 
    public byte[] PrivateKey;
    
    [Port(PortType.Output)]
    public byte[] Data;
    
    public override void Execute() =>
        Data = EncryptionHelper.RsaDecrypt(EncryptedData, PrivateKey, Padding, KeySize);


    public override byte[] Serialize()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(KeySize);
        
        var oaep = Padding.Mode == RSAEncryptionPaddingMode.Oaep;
        writer.Write(oaep);
        if (!oaep) return stream.ToArray();
        
        writer.Write(Padding.OaepHashAlgorithm.Name != null);
        if (Padding.OaepHashAlgorithm.Name != null) 
            writer.Write(Padding.OaepHashAlgorithm.Name);
        return stream.ToArray();
    }

    public override void Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        KeySize = reader.ReadInt32();
        if (reader.ReadBoolean())
            Padding = RSAEncryptionPadding.CreateOaep(new HashAlgorithmName(
                reader.ReadBoolean() ? reader.ReadString() : null
            ));
        else Padding = RSAEncryptionPadding.Pkcs1;
    }
}