using System.IO.Compression;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

public class AssetBundleCompressedSerializer(
    CompressionLevel level,
    Compression.CompressionMethod method = Compression.CompressionMethod.Deflate
) : AssetBundleBinarySerializer
{
    public CompressionLevel Level = level;
    public Compression.CompressionMethod Method = method;

    public override byte[] Serialize(AssetBundle container)
    {
        return Compression.Compress(base.Serialize(container), Level, Method);
    }

    public override AssetBundle? Deserialize(byte[] data)
    {
        return base.Deserialize(Compression.Decompress(data, Method));
    }
}