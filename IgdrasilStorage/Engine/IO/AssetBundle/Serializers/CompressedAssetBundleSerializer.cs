using System.IO.Compression;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

public class CompressedAssetBundleSerializer : BinaryAssetBundleSerializer
{
    public CompressionLevel Level;

    public CompressedAssetBundleSerializer(CompressionLevel level)
    {
        Level = level;
    }

    public override byte[] Serialize(AssetBundle container)
    {
        return Compression.Compress(base.Serialize(container), Level);
    }

    public override AssetBundle? Deserialize(byte[] data)
    {
        return base.Deserialize(Compression.Decompress(data));
    }
    
}