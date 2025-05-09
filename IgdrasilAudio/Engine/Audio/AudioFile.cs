using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Audio.Codecs.Flac;
using IgdrasilEngine.Engine.Audio.Codecs.Opus;
using IgdrasilEngine.Engine.Audio.Codecs.Writers;
using NAudio.Vorbis;
using NAudio.Wave;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio;

public struct AudioFile
{
    // TODO:
    // FLAC AND OGG (VORBIS AND OPUS) SUPPORT IN PRIORITY
    // MP3 AND AAC SUCKS

    public static AudioFile? DecodeWav(Stream data)
    {
        using var reader = new WaveFileReader(data);
        var bytes = new byte[reader.Length];
        reader.ReadExactly(bytes, 0, bytes.Length);
        return new AudioFile(
            bytes, 
            reader.WaveFormat.SampleRate,
            reader.WaveFormat.Channels switch
            {
                1 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Mono8 : BufferFormat.Mono16,
                2 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Stereo8 : BufferFormat.Stereo16,
                _ => throw new FormatException("Audio format is not supported!")
            }, 
            reader.WaveFormat.Encoding
        );
    }
    public static AudioFile? DecodeVorbis(Stream data)
    {
        using var reader = new VorbisWaveReader(data);
        var bytes = new byte[reader.Length];
        reader.ReadExactly(bytes, 0, bytes.Length);
        return new AudioFile(
            bytes, 
            reader.WaveFormat.SampleRate,
            reader.WaveFormat.Channels switch
            {
                1 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Mono8 : BufferFormat.Mono16,
                2 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Stereo8 : BufferFormat.Stereo16,
                _ => throw new FormatException("Audio format is not supported!")
            }, 
            reader.WaveFormat.Encoding
        );
    }
    public static AudioFile? DecodeOpus(Stream data)
    {
         using var reader = new OpusReader(data);
        var bytes = new byte[reader.Length];
        reader.ReadExactly(bytes, 0, bytes.Length);
        return new AudioFile(
            bytes, 
            reader.WaveFormat.SampleRate,
            reader.WaveFormat.Channels switch
            {
                1 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Mono8 : BufferFormat.Mono16,
                2 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Stereo8 : BufferFormat.Stereo16,
                _ => throw new FormatException("Audio format is not supported!")
            }, 
            reader.WaveFormat.Encoding
        );
    }
    public static AudioFile? DecodeFlac(Stream data)
    { 
        using var reader = new FlacReader(data);
        var bytes = new byte[reader.Length];
        reader.ReadExactly(bytes, 0, bytes.Length);
        return new AudioFile(
            bytes, 
            reader.WaveFormat.SampleRate,
            reader.WaveFormat.Channels switch
            {
                1 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Mono8 : BufferFormat.Mono16,
                2 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Stereo8 : BufferFormat.Stereo16,
                _ => throw new FormatException("Audio format is not supported!")
            }, 
            reader.WaveFormat.Encoding
        );
    }
    public static AudioFile? DecodeMp3(Stream data)
    {
        var reader = new Mp3FileReader(data);
        var bytes = new byte[reader.Length];
        reader.ReadExactly(bytes, 0, bytes.Length);
        return new AudioFile(
            bytes, 
            reader.WaveFormat.SampleRate,
            reader.WaveFormat.Channels switch
            {
                1 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Mono8 : BufferFormat.Mono16,
                2 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Stereo8 : BufferFormat.Stereo16,
                _ => throw new FormatException("Audio format is not supported!")
            }, 
            reader.WaveFormat.Encoding
        );
    }
    
    [SerializableField] public BufferFormat Format { get; set; }
    [SerializableField] public WaveFormatEncoding Encoding { get; set; }
    [SerializableField] public byte[] Data { get; set; }
    [SerializableField] public int SampleRate { get; set; }

    public AudioFile(byte[] data, int sampleRate, BufferFormat format, WaveFormatEncoding encoding)
    {
        Data = data;
        SampleRate = sampleRate;
        Format = format;
        Encoding = encoding;
    }

    public AudioFile(string filename)
    {
        throw new NotImplementedException();
    }
    
    public byte[] EncodeWav()
    { 
        using var stream = new MemoryStream();
        using var writer = new WaveFileWriter(stream, GetWaveFormat());
        writer.Write(Data);
        writer.Flush();
        return stream.ToArray();
    }
    public byte[] EncodeVorbis()
    {
        throw new NotImplementedException();
    }
    public byte[] EncodeOpus()
    {
        throw new NotImplementedException();
    }
    public byte[] EncodeFlac()
    {
        throw new NotImplementedException();
    }

    public byte[] EncodeMp3()
    {
        using var stream = new MemoryStream();
        using var writer = new Mp3FileWriter();
        writer.Write(Data);
        writer.Flush();
        return stream.ToArray();
    }

    private WaveFormat GetWaveFormat()
    {
        var channels = Format is BufferFormat.Mono8 or BufferFormat.Mono16 ? 1 : 2;
        var bitsPerSample = Format is BufferFormat.Mono8 or BufferFormat.Stereo8 ? 8 : 16;
        var blockAlign = channels * (bitsPerSample >>> 3);
        var averageBytesPerSecond = SampleRate * blockAlign;
        
        return WaveFormat.CreateCustomFormat(
            Encoding, 
            SampleRate,
            channels,
            averageBytesPerSecond,
            blockAlign,
            bitsPerSample
        );
    }
}