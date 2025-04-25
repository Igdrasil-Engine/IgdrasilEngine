using System.IO.Compression;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

public class AssetBundleCompressedSerializer(
    CompressionLevel level,
    CompressionHelper.CompressionMethod method = CompressionHelper.CompressionMethod.Deflate
) : AssetBundleBinarySerializer
{
    public CompressionLevel Level = level;
    public CompressionHelper.CompressionMethod Method = method;

    public override byte[] Serialize(AssetBundle container)
    {
        return CompressionHelper.Compress(base.Serialize(container), Level, Method);
    }

    public override AssetBundle? Deserialize(byte[] data)
    {
        return base.Deserialize(CompressionHelper.Decompress(data, Method));
    }
}