using System.Diagnostics;
using System.Text;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.Codecs;
using IgdrasilEngine.Engine.IO.Codecs.Image;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class ImageCodecTests
{
    private const string Path = @"D:\Projects\CSharpProjects\IgdrasilEngine\IgdrasilProjectTests";
    
    private static readonly string[] Imgs = [
        $@"{Path}\TestData\Tiles\tile_0000.png",
        $@"{Path}\TestData\Tiles\tile_0001.png",
        $@"{Path}\TestData\Tiles\tile_0002.png",
        $@"{Path}\TestData\Tiles\tile_0003.png",
        $@"{Path}\TestData\Tiles\tile_0004.png",
        $@"{Path}\TestData\Tiles\tile_0005.png",
        $@"{Path}\TestData\Tiles\tile_0006.png",
        $@"{Path}\TestData\Tiles\tile_0007.png",
        $@"{Path}\TestData\Images\0.jpg",
        $@"{Path}\TestData\Images\1.jpg",
        $@"{Path}\TestData\Images\3.jpg"
    ];

    private static readonly ILogger Logger = Igdrasil.GetLogger("Test");

    [SetUp]
    public void SetUp()
    {
        Igdrasil.LogLevel = LoggingLevel.All;
        Directory.CreateDirectory($@"{Path}\TestData\Img");
        for (var i = 0; i < Imgs.Length; i++)
        {
            var stream = File.OpenRead(Imgs[i]);
            var image = new RawImage(stream);
            stream.Close();
            stream = File.OpenWrite(@$"{Path}\TestData\Img\{i}.png");
            image.SavePng(stream);
            stream.Close();
        }
    }
    
    [Test]
    public void NighthoggCodecTest()
    {
        Directory.CreateDirectory($@"{Path}\TestData\Nic");
        for (var i = 0; i < Imgs.Length; i++)
        {
            var stream = File.OpenRead(Imgs[i]);
            var image = new RawImage(stream);
            stream.Close();
            Igdrasil.GetLogger("Test");
            Logger.Info($"Image Size: {image.Data.Length}");

            var stopwatch = Stopwatch.StartNew();
            var bytes = NighthoggImageCodec.Encode(image);
            stopwatch.Stop();

            Logger.Info($"Encode Time: {stopwatch.Elapsed}");
            Logger.Info($"Encoded Size: {bytes.Length}");
            Logger.Info($"Compression Rate: {(float)image.Data.Length / bytes.Length}");

            stopwatch.Restart();
            var decoded = NighthoggImageCodec.Decode(bytes);
            stopwatch.Stop();

            Logger.Info($"Decode Time: {stopwatch.Elapsed}");
            stream = File.OpenWrite(@$"{Path}\TestData\Nic\{i}.png");
            decoded.SavePng(stream);
            stream.Close();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(decoded.Width, Is.EqualTo(image.Width));
                Assert.That(decoded.Height, Is.EqualTo(image.Height));
                Assert.That(decoded.Data, Has.Length.EqualTo(image.Data.Length));
            }
        }
    }
    
    [Test]
    public void OptimizedNighthoggCodecTest()
    {
        Directory.CreateDirectory($@"{Path}\TestData\NicO");
        for (var i = 0; i < Imgs.Length; i++)
        {
            var stream = File.OpenRead(Imgs[i]);
            var image = new RawImage(stream);
            stream.Close();
            Igdrasil.GetLogger("Test");
            Logger.Info($"Image Size: {image.Data.Length}");

            var stopwatch = Stopwatch.StartNew();
            var bytes = NighthoggImageCodecOptimized.Encode(image);
            stopwatch.Stop();

            Logger.Info($"Encode Time: {stopwatch.Elapsed}");
            Logger.Info($"Encoded Size: {bytes.Length}");
            Logger.Info($"Compression Rate: {(float)image.Data.Length / bytes.Length}");

            stopwatch.Restart();
            var decoded = NighthoggImageCodecOptimized.Decode(bytes);
            stopwatch.Stop();

            Logger.Info($"Decode Time: {stopwatch.Elapsed}");
            stream = File.OpenWrite(@$"{Path}\TestData\NicO\{i}.png");
            decoded.SavePng(stream);
            stream.Close();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(decoded.Width, Is.EqualTo(image.Width));
                Assert.That(decoded.Height, Is.EqualTo(image.Height));
                Assert.That(decoded.Data, Has.Length.EqualTo(image.Data.Length));
            }
        }
    }

    [Test]
    public void MoonlightCodecTest()
    {
        Directory.CreateDirectory($@"{Path}\TestData\Mlc");
        for (var i = 0; i < Imgs.Length; i++)
        {
            var stream = File.OpenRead(Imgs[i]);
            var image = new RawImage(stream);
            stream.Close();
            Igdrasil.GetLogger("Test");
            Logger.Info($"Image Size: {image.Data.Length}");
            MoonlightImageCodec.Logger = Logger;

            var stopwatch = Stopwatch.StartNew();
            var bytes = MoonlightImageCodec.Encode(image);
            stopwatch.Stop();

            Logger.Info($"Encode Time: {stopwatch.Elapsed}");
            Logger.Info($"Encoded Size: {bytes.Length}");
            Logger.Info($"Compression Rate: {(float)image.Data.Length / bytes.Length}");

            stopwatch.Restart();
            var decoded = MoonlightImageCodec.Decode(bytes);
            stopwatch.Stop();

            Logger.Info($"Decode Time: {stopwatch.Elapsed}");
            stream = File.OpenWrite(@$"{Path}\TestData\Mlc\{i}.png");
            decoded.SavePng(stream);
            stream.Close();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(decoded.Width, Is.EqualTo(image.Width));
                Assert.That(decoded.Height, Is.EqualTo(image.Height));
                Assert.That(decoded.Data, Has.Length.EqualTo(image.Data.Length));
            }
        }
    }
    // [Test]
    // public void LoraCrunchCodecTest()
    // {
    //     Directory.CreateDirectory(@"{path}\TestData\Lora");
    //     var images = new RawImage[Imgs.Length];
    //     for (var i = 0; i < Imgs.Length; i++)
    //     {
    //         var stream = File.OpenRead(Imgs[i]);
    //         images[i] = new RawImage(stream);
    //         stream.Close();
    //     }
    //     Logger.Info($"Image Size: {images[0].Data.Length}");
    //     var bytes = LoraCrunchImageCodec.Encode(
    //         images, Random.Shared, 64, 100000
    //     );
    //     Logger.Info($"Encoded Size: {bytes.Length}");
    //     Logger.Info($"Compression Rate: {(float)images[0].Data.Length * images.Length / bytes.Length}");
    //     for (var i = 0; i < Imgs.Length; i++)
    //     {
    //         var decoded = LoraCrunchImageCodec.Decode(bytes, i);
    //         var stream = File.OpenWrite(@$"{path}\TestData\Lora\{i}.png");
    //         decoded.SavePng(stream);
    //         stream.Close();
    //         Assert.Multiple(() =>
    //         {
    //             Assert.That(decoded.Width, Is.EqualTo(images[i].Width));
    //             Assert.That(decoded.Height, Is.EqualTo(images[i].Height));
    //             Assert.That(decoded.Data, Has.Length.EqualTo(images[i].Data.Length));
    //         });
    //     }
    // }
}
