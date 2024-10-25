using System.IO.Compression;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

public class AssetBundleEncryptedSerializer(
    byte[] key,
    byte[] iv,
    CompressionLevel level,
    Compression.CompressionMethod method = Compression.CompressionMethod.Deflate
) : AssetBundleCompressedSerializer(level, method)
{
    public override byte[] Serialize(AssetBundle container)
    {
        return Encryption.AesEncrypt(base.Serialize(container), key, iv);
    }

    public override AssetBundle? Deserialize(byte[] data)
    {
        return base.Deserialize(Encryption.AesDecrypt(data, key, iv));
    }
}