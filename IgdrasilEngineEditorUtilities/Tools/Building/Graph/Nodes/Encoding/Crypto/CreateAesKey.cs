using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Crypto;

[Node("Encoding/Encryption")]
public class CreateAesKey : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    public int KeyBytes = 32;
    [Port(PortType.Input), ShowInInspector]
    public string Word = "";
    
    [Port(PortType.Output)]
    public byte[] Key;
    
    public override void Execute() =>
        Key = EncryptionHelper.AesCreateKey(Word, KeyBytes);


    public override byte[] Serialize()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(KeyBytes);
        writer.Write(Word);
        return stream.ToArray();
    }

    public override void Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        KeyBytes = reader.ReadInt32();
        Word = reader.ReadString();
    }
}