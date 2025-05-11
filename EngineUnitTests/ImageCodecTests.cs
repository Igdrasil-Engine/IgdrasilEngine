using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.Codecs;
using IgdrasilEngine.Engine.Utils.Logging;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace EngineUnitTests;

[TestFixture]
public class ImageCodecTests
{
    private const string Img = 
        @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Images\3.jpg";
    private static readonly ILogger Logger = Igdrasil.GetLogger("Test");

    [SetUp]
    public void SetUp()
    {
        
        var stream = File.OpenRead(Img);
        var image = new RawImage(stream);
        stream = File.OpenWrite(@"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\img.png");
        image.SavePng(stream);
        stream.Close();
    }
    
    [Test]
    public void NighthoggCodecTest()
    {
        var stream = File.OpenRead(Img);
        var image = new RawImage(stream);
        Igdrasil.GetLogger("Test");
        Logger.Info($"Image Size: {image.Data.Length}");
        var bytes = NighthoggImageCodec.Encode(
            image
        );
        Logger.Info($"Encoded Size: {bytes.Length}");
        Logger.Info($"Compression Rate: {(float)image.Data.Length / bytes.Length}");
        var decoded = NighthoggImageCodec.Decode(bytes);
        stream = File.OpenWrite(@"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\nic.png");
        decoded.SavePng(stream);
        stream.Close();
        Assert.Multiple(() =>
        {
            Assert.That(decoded.Width, Is.EqualTo(image.Width));
            Assert.That(decoded.Height, Is.EqualTo(image.Height));
            Assert.That(decoded.Data, Has.Length.EqualTo(image.Data.Length));
        });
    }
    [Test]
    public void LoraCrunchCodecTest()
    {
        var stream = File.OpenRead(Img);
        var image = new RawImage(stream);
        Logger.Info($"Image Size: {image.Data.Length}");
        var bytes = LoraCrunchImageCodec.Encode(
            image, Random.Shared, 128, 1000
        );
        Logger.Info($"Encoded Size: {bytes.Length}");
        Logger.Info($"Compression Rate: {(float)image.Data.Length / bytes.Length}");
        var decoded = LoraCrunchImageCodec.Decode(bytes);
        stream = File.OpenWrite(@"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\lora.png");
        decoded.SavePng(stream);
        stream.Close();
        Assert.Multiple(() =>
        {
            Assert.That(decoded.Width, Is.EqualTo(image.Width));
            Assert.That(decoded.Height, Is.EqualTo(image.Height));
            Assert.That(decoded.Data, Has.Length.EqualTo(image.Data.Length));
        });
    }
}