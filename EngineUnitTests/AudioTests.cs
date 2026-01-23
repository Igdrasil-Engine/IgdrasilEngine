using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Audio;
using IgdrasilLogging.Engine.Logging;

namespace EngineUnitTests;

[TestFixture]
public class AudioTests
{
    [SetUp]
    public void Setup()
    {
        Igdrasil.LogLevel = LoggingLevel.All;
    }
    
    [Test]
    public void Mp3ToWav()
    {
        var file = AudioFile.Decode(
            @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Audio\vine-boom.mp3"
        );
        File.WriteAllBytes(
            @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Audio\vine-boom.mp3.wav",
            file.EncodeWav()
        );
    }
    [Test]
    public void FlacToWav()
    {
        var file = AudioFile.Decode(
            @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Audio\vine-boom.flac"
        );
        File.WriteAllBytes(
            @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Audio\vine-boom.flac.wav",
            file.EncodeWav()
        );
    }
    [Test]
    public void OpusToWav()
    {
        var file = AudioFile.Decode(
            @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Audio\vine-boom.opus"
        );
        File.WriteAllBytes(
            @"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Audio\vine-boom.opus.wav",
            file.EncodeWav()
        );
    }
}