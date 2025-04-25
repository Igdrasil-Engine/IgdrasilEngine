using System.IO.Compression;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

public class AssetBundleEncryptedSerializer(
    byte[] key,
    byte[] iv,
    CompressionLevel level,
    CompressionHelper.CompressionMethod method = CompressionHelper.CompressionMethod.Deflate
) : AssetBundleCompressedSerializer(level, method)
{
    public override byte[] Serialize(AssetBundle container)
    {
        return EncryptionHelper.AesEncrypt(base.Serialize(container), key, iv);
    }

    public override AssetBundle? Deserialize(byte[] data)
    {
        return base.Deserialize(EncryptionHelper.AesDecrypt(data, key, iv));
    }
}