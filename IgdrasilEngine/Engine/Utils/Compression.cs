using System.IO.Compression;

namespace IgdrasilEngine.Engine.Utils;

public static class Compression
{
    public static byte[] Compress(byte[] data, CompressionLevel level)
    {
        var output = new MemoryStream();
        using (var deflate = new DeflateStream(output, level))
            deflate.Write(data, 0, data.Length);
        return output.ToArray();
    }
    public static byte[] Decompress(byte[] data)
    {
        var input = new MemoryStream(data);
        var output = new MemoryStream();
        using (var deflate = new DeflateStream(input, CompressionMode.Decompress))
            deflate.CopyTo(output);
        
        return output.ToArray();
    }
}