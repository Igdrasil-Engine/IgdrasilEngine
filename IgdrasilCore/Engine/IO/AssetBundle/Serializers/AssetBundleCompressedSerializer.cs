using System.IO.Compression;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

public class AssetBundleCompressedSerializer(
    CompressionLevel level,
    CompressionMethod method = CompressionMethod.Deflate
) : AssetBundleBinarySerializer
{
    public CompressionLevel Level = level;
    public CompressionMethod Method = method;

    public override byte[] Serialize(AssetBundle container)
    {
        return CompressionHelper.Compress(base.Serialize(container), Level, Method);
    }

    public override AssetBundle? Deserialize(byte[] data)
    {
        return base.Deserialize(CompressionHelper.Decompress(data, Method));
    }
}