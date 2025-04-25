using System.IO.Compression;

namespace IgdrasilEngine.Engine.Utils.Compression;

public static class CompressionHelper
{
    public static byte[] DeflateCompress(byte[] data, CompressionLevel level)
    {
        var output = new MemoryStream();
        using (var deflate = new DeflateStream(output, level))
            deflate.Write(data, 0, data.Length);
        return output.ToArray();
    }
    public static async Task<byte[]> DeflateCompressAsync(byte[] data, CompressionLevel level)
    {
        var output = new MemoryStream();
        await using (var deflate = new DeflateStream(output, level))
            await deflate.WriteAsync(data);
        return output.ToArray();
    }
    public static byte[] DeflateDecompress(byte[] data)
    {
        var input = new MemoryStream(data);
        var output = new MemoryStream();
        using (var deflate = new DeflateStream(input, CompressionMode.Decompress))
            deflate.CopyTo(output);
        
        return output.ToArray();
    }
    public static async Task<byte[]> DeflateDecompressAsync(byte[] data)
    {
        var input = new MemoryStream(data);
        var output = new MemoryStream();
        await using (var deflate = new DeflateStream(input, CompressionMode.Decompress))
            await deflate.CopyToAsync(output);
        
        return output.ToArray();
    }
    
    
    public static byte[] GZipCompress(byte[] data, CompressionLevel level)
    {
        var output = new MemoryStream();
        using (var deflate = new GZipStream(output, level))
            deflate.Write(data, 0, data.Length);
        return output.ToArray();
    }
    public static async Task<byte[]> GZipCompressAsync(byte[] data, CompressionLevel level)
    {
        var output = new MemoryStream();
        await using (var deflate = new GZipStream(output, level))
            await deflate.WriteAsync(data);
        return output.ToArray();
    }
    public static byte[] GZipDecompress(byte[] data)
    {
        var input = new MemoryStream(data);
        var output = new MemoryStream();
        using (var deflate = new GZipStream(input, CompressionMode.Decompress))
            deflate.CopyTo(output);
        
        return output.ToArray();
    }
    public static async Task<byte[]> GZipDecompressAsync(byte[] data)
    {
        var input = new MemoryStream(data);
        var output = new MemoryStream();
        await using (var deflate = new GZipStream(input, CompressionMode.Decompress))
            await deflate.CopyToAsync(output);
        
        return output.ToArray();
    }
    
    public static byte[] BrotliCompress(byte[] data, CompressionLevel level)
    {
        var output = new MemoryStream();
        using (var deflate = new BrotliStream(output, level))
            deflate.Write(data, 0, data.Length);
        return output.ToArray();
    }  
    public static async Task<byte[]> BrotliCompressAsync(byte[] data, CompressionLevel level)
    {
        var output = new MemoryStream();
        await using (var deflate = new BrotliStream(output, level))
            await deflate.WriteAsync(data);
        return output.ToArray();
    }
    public static byte[] BrotliDecompress(byte[] data)
    {
        var input = new MemoryStream(data);
        var output = new MemoryStream();
        using (var deflate = new BrotliStream(input, CompressionMode.Decompress))
            deflate.CopyTo(output);
        
        return output.ToArray();
    }
    public static async Task<byte[]> BrotliDecompressAsync(byte[] data)
    {
        var input = new MemoryStream(data);
        var output = new MemoryStream();
        await using (var deflate = new BrotliStream(input, CompressionMode.Decompress))
            await deflate.CopyToAsync(output);
        
        return output.ToArray();
    }
    
    public static byte[] ZLibCompress(byte[] data, CompressionLevel level)
    {
        var output = new MemoryStream();
        using (var deflate = new ZLibStream(output, level))
            deflate.Write(data, 0, data.Length);
        return output.ToArray();
    }
    public static async Task<byte[]> ZLibCompressAsync(byte[] data, CompressionLevel level)
    {
        var output = new MemoryStream();
        await using (var deflate = new ZLibStream(output, level))
            await deflate.WriteAsync(data);
        return output.ToArray();
    }
    public static byte[] ZLibDecompress(byte[] data)
    {
        var input = new MemoryStream(data);
        var output = new MemoryStream();
        using (var deflate = new ZLibStream(input, CompressionMode.Decompress))
            deflate.CopyTo(output);
        
        return output.ToArray();
    }
    public static async Task<byte[]> ZLibDecompressAsync(byte[] data)
    {
        var input = new MemoryStream(data);
        var output = new MemoryStream();
        await using (var deflate = new ZLibStream(input, CompressionMode.Decompress))
            await deflate.CopyToAsync(output);
        
        return output.ToArray();
    }
    
    public static byte[] LzmaCompress(byte[] data, CompressionLevel level) => SevenZipHelper.Compress(data, level);

    public static async Task<byte[]> LzmaCompressAsync(byte[] data, CompressionLevel level) => 
        await Task.Run(() => LzmaCompress(data, level));
    public static byte[] LzmaDecompress(byte[] data) => SevenZipHelper.Decompress(data);
    public static async Task<byte[]> LzmaDecompressAsync(byte[] data) => 
        await Task.Run(() => LzmaDecompress(data));
    
    
    public static byte[] Compress(byte[] data, CompressionLevel level, CompressionMethod method = CompressionMethod.Deflate)
    {
        return method switch
        {
            CompressionMethod.Deflate => DeflateCompress(data, level),
            CompressionMethod.GZip => GZipCompress(data, level),
            CompressionMethod.Brotli => BrotliCompress(data, level),
            CompressionMethod.ZLib => ZLibCompress(data, level),
            CompressionMethod.LZMA => LzmaCompress(data, level),
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
        };
    }
    public static async Task<byte[]> CompressAsync(byte[] data, CompressionLevel level, CompressionMethod method = CompressionMethod.Deflate)
    {
        return method switch
        {
            CompressionMethod.Deflate => await DeflateCompressAsync(data, level),
            CompressionMethod.GZip => await GZipCompressAsync(data, level),
            CompressionMethod.Brotli => await BrotliCompressAsync(data, level),
            CompressionMethod.ZLib => await ZLibCompressAsync(data, level),
            CompressionMethod.LZMA => await LzmaCompressAsync(data, level),
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
        };
    }
    public static byte[] Decompress(byte[] data, CompressionMethod method = CompressionMethod.Deflate)
    {
        return method switch
        {
            CompressionMethod.Deflate => DeflateDecompress(data),
            CompressionMethod.GZip => GZipDecompress(data),
            CompressionMethod.Brotli => BrotliDecompress(data),
            CompressionMethod.ZLib => ZLibDecompress(data),
            CompressionMethod.LZMA => LzmaDecompress(data),
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
        };
    }
    public static async Task<byte[]> DecompressAsync(byte[] data, CompressionMethod method = CompressionMethod.Deflate)
    {
        return method switch
        {
            CompressionMethod.Deflate => await DeflateDecompressAsync(data),
            CompressionMethod.GZip => await GZipDecompressAsync(data),
            CompressionMethod.Brotli => await BrotliDecompressAsync(data),
            CompressionMethod.ZLib => await ZLibDecompressAsync(data),
            CompressionMethod.LZMA => await LzmaDecompressAsync(data),
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
        };
    }

    public enum CompressionMethod
    {
        Deflate,
        GZip,
        Brotli,
        ZLib,
        LZMA
    }
}