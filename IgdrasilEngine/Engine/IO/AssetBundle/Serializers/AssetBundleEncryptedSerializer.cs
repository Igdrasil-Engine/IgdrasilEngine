using System.IO.Compression;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

public class AssetBundleEncryptedSerializer : AssetBundleCompressedSerializer
{
    private readonly byte[] _key;
    private readonly byte[] _iv;
    public AssetBundleEncryptedSerializer(CompressionLevel level, byte[] key, byte[] iv) : base(level)
    {
        _key = key;
        _iv = iv;
    }

    public override byte[] Serialize(AssetBundle container)
    {
        return Encryption.AesEncrypt(base.Serialize(container), _key, _iv);
    }

    public override AssetBundle? Deserialize(byte[] data)
    {
        return base.Deserialize(Encryption.AesDecrypt(data, _key, _iv));
    }
}