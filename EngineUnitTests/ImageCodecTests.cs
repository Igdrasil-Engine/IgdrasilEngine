using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.Codecs;
using IgdrasilLogging.Engine.Logging;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace EngineUnitTests;

[TestFixture]
public class ImageCodecTests
{
    private static readonly string[] Imgs = [
        @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Tiles\tile_0000.png",
        @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Tiles\tile_0001.png",
        @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Tiles\tile_0002.png",
        @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Tiles\tile_0003.png",
        @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Tiles\tile_0004.png",
        @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Tiles\tile_0005.png",
        @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Tiles\tile_0006.png",
        @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Tiles\tile_0007.png"
    ];

    private static readonly ILogger Logger = Igdrasil.GetLogger("Test");

    [SetUp]
    public void SetUp()
    {
        Directory.CreateDirectory(@"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Img");
        for (var i = 0; i < Imgs.Length; i++)
        {
            var stream = File.OpenRead(Imgs[i]);
            var image = new RawImage(stream);
            stream.Close();
            stream = File.OpenWrite(@$"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Img\{i}.png");
            image.SavePng(stream);
            stream.Close();
        }
    }
    
    [Test]
    public void NighthoggCodecTest()
    {
        Directory.CreateDirectory(@"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Nic");
        for (var i = 0; i < Imgs.Length; i++)
        {
            var stream = File.OpenRead(Imgs[i]);
            var image = new RawImage(stream);
            stream.Close();
            Igdrasil.GetLogger("Test");
            Logger.Info($"Image Size: {image.Data.Length}");
            var bytes = NighthoggImageCodec.Encode(
                image
            );
            Logger.Info($"Encoded Size: {bytes.Length}");
            Logger.Info($"Compression Rate: {(float)image.Data.Length / bytes.Length}");
            var decoded = NighthoggImageCodec.Decode(bytes);
            stream = File.OpenWrite(@$"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Nic\{i}.png");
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
    //     Directory.CreateDirectory(@"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Lora");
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
    //         var stream = File.OpenWrite(@$"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Lora\{i}.png");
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