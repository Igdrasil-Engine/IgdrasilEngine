using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Audio;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class AudioTests
{
    private const string Path = @"D:\Projects\CSharpProjects\IgdrasilEngine\IgdrasilProjectTests";
    [SetUp]
    public void Setup()
    {
        Igdrasil.LogLevel = LoggingLevel.All;
    }
    
    [Test]
    public void Mp3ToWav()
    {
        var file = AudioFile.Decode(
            $@"{Path}\TestData\Audio\vine-boom.mp3"
        );
        File.WriteAllBytes(
            $@"{Path}\TestData\Audio\vine-boom.mp3.wav",
            file.EncodeWav()
        );
    }
    [Test]
    public void FlacToWav()
    {
        var file = AudioFile.Decode(
            $@"{Path}\TestData\Audio\vine-boom.flac"
        );
        File.WriteAllBytes(
            $@"{Path}\TestData\Audio\vine-boom.flac.wav",
            file.EncodeWav()
        );
    }
    [Test]
    public void OpusToWav()
    {
        var file = AudioFile.Decode(
            $@"{Path}\TestData\Audio\vine-boom.opus"
        );
        File.WriteAllBytes(
            $@"{Path}\TestData\Audio\vine-boom.opus.wav",
            file.EncodeWav()
        );
    }
}