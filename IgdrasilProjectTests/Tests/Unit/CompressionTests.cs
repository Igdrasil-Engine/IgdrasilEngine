using System.Diagnostics;
using System.IO.Compression;
using IgdrasilEngine.Engine.Utils.Compression;
using static IgdrasilEngine.Engine.Utils.Compression.CompressionHelper;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class CompressionTests
{
    private const string Path = @"D:\Projects\CSharpProjects\IgdrasilEngine\IgdrasilRender\bin\Debug\net8.0\IgdrasilRender.dll";
    
    [Test]
    public void DeflateNoCompression()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.NoCompression);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void DeflateFastest()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.Fastest);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void DeflateOptimal()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.Optimal);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void DeflateSmallestSize()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.SmallestSize);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    
    [Test]
    public void ZLibNoCompression()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.NoCompression, CompressionMethod.ZLib);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.ZLib);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void ZLibFastest()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.Fastest, CompressionMethod.ZLib);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.ZLib);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void ZLibOptimal()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.Optimal, CompressionMethod.ZLib);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.ZLib);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void ZLibSmallestSize()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.SmallestSize, CompressionMethod.ZLib);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.ZLib);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    
    [Test]
    public void GZipNoCompression()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.NoCompression, CompressionMethod.GZip);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.GZip);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void GZipFastest()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.Fastest, CompressionMethod.GZip);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.GZip);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void GZipOptimal()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.Optimal, CompressionMethod.GZip);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.GZip);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void GZipSmallestSize()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.SmallestSize, CompressionMethod.GZip);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.GZip);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    
    [Test]
    public void BrotliNoCompression()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.NoCompression, CompressionMethod.Brotli);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.Brotli);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void BrotliFastest()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.Fastest, CompressionMethod.Brotli);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.Brotli);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void BrotliOptimal()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.Optimal, CompressionMethod.Brotli);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.Brotli);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void BrotliSmallestSize()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.SmallestSize, CompressionMethod.Brotli);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.Brotli);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    
    [Test]
    public void LzmaNoCompression()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.NoCompression, CompressionMethod.LZMA);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.LZMA);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void LzmaFastest()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.Fastest, CompressionMethod.LZMA);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.LZMA);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void LzmaOptimal()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.Optimal, CompressionMethod.LZMA);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.LZMA);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void LzmaSmallestSize()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.SmallestSize, CompressionMethod.LZMA);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.LZMA);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    
    [Test]
    public void LzhamNoCompression()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.NoCompression, CompressionMethod.LZHAM);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.LZHAM);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void LzhamFastest()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.Fastest, CompressionMethod.LZHAM);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.LZHAM);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void LzhamOptimal()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.Optimal, CompressionMethod.LZHAM);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.LZHAM);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    [Test]
    public void LzhamSmallestSize()
    {
       var data = File.ReadAllBytes(Path);
        Console.WriteLine("Data Length: {0}", data.Length);
        
        var sw = Stopwatch.StartNew();
        var compressed = Compress(data, CompressionLevel.SmallestSize, CompressionMethod.LZHAM);
        sw.Stop();
        Console.WriteLine("Compressed Length: {0}", compressed.Length);
        Console.WriteLine("Compression Rate: {0:f2}", (float) data.Length / compressed.Length);
        Console.WriteLine("Compression Time: {0:c}", sw.Elapsed);
        
        sw.Restart();
        var uncompressed = Decompress(compressed, CompressionMethod.LZHAM);
        sw.Stop();
        Console.WriteLine("Decompression Time: {0:c}", sw.Elapsed);
        
        Assert.That(uncompressed, Is.EqualTo(data));
    }
    
}