using FFMpegCore;
using FFMpegCore.Pipes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.IO.Audio;
using NAudio.Wave;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio;

public struct AudioFile
{
    private static MemoryStream ConvertAudio(Stream input,
        Action<FFMpegArgumentOptions>? outOptions = null)
    {
        var output = new MemoryStream();
        FFMpegArguments
            .FromPipeInput(new StreamPipeSource(input))
            .OutputToPipe(new StreamPipeSink(output), outOptions)
            .NotifyOnError(AudioSystem.Logger.Error)
            .NotifyOnProgress(line => AudioSystem.Logger.Debug("Progress: {0:G}", line))
            .ProcessSynchronously();
        
        if (output.Length == 0)
            throw new InvalidOperationException("FFmpeg did not output any data.");
        
        output.Seek(0, SeekOrigin.Begin);
        return output;
    }
    public static AudioFile DecodeWav(Stream data)
    {
        using var reader = new FixedWaveReader(data);
        var bytes = new byte[reader.Length];
        reader.ReadExactly(bytes, 0, bytes.Length);
        var list = reader.ExtraChunks.Find(chunk => chunk.Identifier == 1414744396);
        if (list != null)
        {
            var listData = reader.GetChunkData(list);
            var type = System.Text.Encoding.ASCII.GetString(listData[..4]);
            switch (type)
            {
                case "INFO":
                    
                    break;
                default:
                    AudioSystem.Logger.Error("Unknown type: {0}", type);
                    break;
            }
        }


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
        using var stream = ConvertAudio(
            data, 
            outOptions: options => options
                .WithAudioCodec("pcm_s16le")
                .ForceFormat("wav")
        );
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
    private byte[] ConvertAudio(Action<FFMpegArgumentOptions>? outOptions = null)
    {
        using var input = new MemoryStream(EncodeWav());
        return ConvertAudio(input, outOptions).ToArray();
    }
    
    public byte[] EncodeWav()
    { 
        using var stream = new MemoryStream();
        using var writer = new WaveFileWriter(stream, GetWaveFormat());
        writer.Write(Data);
        writer.Flush();
        return stream.ToArray();
    }
    public byte[] EncodeVorbis() => ConvertAudio(
        outOptions: options => options
            .WithAudioCodec("libvorbis")
            .ForceFormat("vorbis")
    );
    public byte[] EncodeOpus() => ConvertAudio(
        outOptions: options => options
            .WithAudioCodec("libopus")
            .ForceFormat("opus")
    );
    public byte[] EncodeFlac() => ConvertAudio(
        outOptions: options => options
            .WithAudioCodec("flac")
            .ForceFormat("flac")
    );

    public byte[] EncodeMp3() => ConvertAudio(
        outOptions: options => options
            .WithAudioCodec("mp3")
            .ForceFormat("mp3")
    );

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