using IgdrasilEngine.Engine.Audio.Codecs.Flac;

namespace EngineUnitTests;

[TestFixture]
public class AudioCodecTests
{

    [Test]
    public void FlacReaderTest()
    {
        using var stream = File.OpenRead(@"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Audio\vine-boom.flac");
        using var reader = new FlacReader(stream, false);
    }
}