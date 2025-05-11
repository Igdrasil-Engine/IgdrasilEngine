using FFMpegCore;
using FFMpegCore.Pipes;
using IgdrasilEngine.Engine.Attributes;
using NAudio.Wave;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio;

public struct AudioFile
{
    private static MemoryStream ConvertAudio(Stream input, string codec)
    {
        var output = new  MemoryStream();
        FFMpegArguments
            .FromPipeInput(new StreamPipeSource(input))
            .OutputToPipe(
                new StreamPipeSink(output),
                options => options.WithAudioCodec(codec)
            );
        return output;
    }
    public static AudioFile DecodeWav(Stream data)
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
    public static AudioFile Decode(Stream data)
    {
        using var stream = ConvertAudio(data, "pcm_s16le");
        return DecodeWav(stream);
    }
    public static AudioFile Decode(string filepath)
    {
        using var stream = File.OpenRead(filepath);
        return Decode(stream);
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
    private byte[] ConvertAudio(string codec)
    {
        using var input = new MemoryStream(EncodeWav());
        return ConvertAudio(input, codec).ToArray();
    }
    
    public byte[] EncodeWav()
    { 
        using var stream = new MemoryStream();
        using var writer = new WaveFileWriter(stream, GetWaveFormat());
        writer.Write(Data);
        writer.Flush();
        return stream.ToArray();
    }
    public byte[] EncodeVorbis() => ConvertAudio("libvorbis");
    public byte[] EncodeOpus() => ConvertAudio("libopus");
    public byte[] EncodeFlac() => ConvertAudio("flac");

    public byte[] EncodeMp3() => ConvertAudio("mp3");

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