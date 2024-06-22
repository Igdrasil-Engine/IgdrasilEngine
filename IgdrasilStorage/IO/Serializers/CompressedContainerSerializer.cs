using System.IO.Compression;
using IgdrasilEngine.Engine.IO.Container;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.IO.Serializers;

public class CompressedContainerSerializer : BinaryContainerSerializer
{
    public CompressionLevel Level;

    public CompressedContainerSerializer(CompressionLevel level)
    {
        Level = level;
    }

    public override byte[] Serialize(UniversalObjectContainer container)
    {
        return Compression.Compress(base.Serialize(container), Level);
    }

    public override UniversalObjectContainer? Deserialize(byte[] data)
    {
        return base.Deserialize(Compression.Decompress(data));
    }
    
}