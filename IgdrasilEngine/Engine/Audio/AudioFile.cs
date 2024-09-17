using IgdrasilEngine.Editor.Attributes;
using NAudio.Wave;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio;

public struct AudioFile
{
    [SerializableField] public BufferFormat Format { get; set; }
    [SerializableField] public byte[] Data { get; set; }
    [SerializableField] public int SampleRate { get; set; }

    public AudioFile(BufferFormat format, byte[] data, int sampleRate)
    {
        Format = format;
        Data = data;
        SampleRate = sampleRate;
    }

    public static AudioFile Load(Stream stream)
    {
        try {
            using var reader = new StreamMediaFoundationReader(stream);

            var audioData = new byte[reader.Length];
            reader.Read(audioData, 0, audioData.Length);
            var format = reader.WaveFormat.Channels switch
            {
                1 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Mono8 : BufferFormat.Mono16,
                2 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Stereo8 : BufferFormat.Stereo16,
                _ => throw new FormatException("Audio format is not supported!")
            };
            var sampleRate = reader.WaveFormat.SampleRate;
            
            return new AudioFile(format, audioData, sampleRate);
        }
        catch (Exception)
        {
            // ignored
        }

        throw new FormatException("Audio format is not supported!");
    }
    public static AudioFile Load(string file)
    {
        try {
            using var reader = new AudioFileReader(file);

            var audioData = new byte[reader.Length];
            reader.Read(audioData, 0, audioData.Length);
            var format = reader.WaveFormat.Channels switch
            {
                1 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Mono8 : BufferFormat.Mono16,
                2 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Stereo8 : BufferFormat.Stereo16,
                _ => throw new FormatException("Audio format is not supported!")
            };
            var sampleRate = reader.WaveFormat.SampleRate;
            
            return new AudioFile(format, audioData, sampleRate);
        }
        catch (Exception)
        {
            // ignored
        }

        throw new FormatException("Audio format is not supported!");
    }

    public void SaveWav(Stream stream, WaveFormatEncoding encoding)
    {
        using var writer = new WaveFileWriter(stream, GetWaveFormat(encoding));
        writer.Write(Data);
    }

    public void SaveAiff(Stream stream, WaveFormatEncoding encoding)
    {
        using var writer = new AiffFileWriter(stream, GetWaveFormat(encoding));
        writer.Write(Data);
    }

    private WaveFormat GetWaveFormat(WaveFormatEncoding encoding)
    {
        var channels = Format is BufferFormat.Mono8 or BufferFormat.Mono16 ? 1 : 2;
        var bitsPerSample = Format is BufferFormat.Mono8 or BufferFormat.Stereo8 ? 8 : 16;
        var blockAlign = channels * (bitsPerSample >>> 3);
        var averageBytesPerSecond = SampleRate * blockAlign;
        
        return WaveFormat.CreateCustomFormat(
            encoding, 
            SampleRate,
            channels,
            averageBytesPerSecond,
            blockAlign,
            bitsPerSample
        );
    }
}