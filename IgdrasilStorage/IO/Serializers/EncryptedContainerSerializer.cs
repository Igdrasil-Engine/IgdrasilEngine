using System.IO.Compression;
using IgdrasilEngine.Engine.IO.Container;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.IO.Serializers;

public class EncryptedContainerSerializer : CompressedContainerSerializer
{
    private readonly byte[] _key;
    private readonly byte[] _iv;
    public EncryptedContainerSerializer(CompressionLevel level, byte[] key, byte[] iv) : base(level)
    {
        _key = key;
        _iv = iv;
    }

    public override byte[] Serialize(UniversalObjectContainer container)
    {
        return Encryption.Encrypt(base.Serialize(container), _key, _iv);
    }

    public override UniversalObjectContainer? Deserialize(byte[] data)
    {
        return base.Deserialize(Encryption.Decrypt(data, _key, _iv));
    }
    
}