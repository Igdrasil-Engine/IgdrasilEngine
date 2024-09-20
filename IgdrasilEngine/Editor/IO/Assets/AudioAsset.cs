using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Audio;
using IgdrasilEngine.Engine.IO.Encoding;
using NAudio.Lame;
using NAudio.Wave;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Editor.IO.Assets;

public class AudioAsset
{
    [SerializableField] public Codec AudioCodec { get; }
    [SerializableField] public BufferFormat Format { get; set; }
    [SerializableField] public byte[] Data { get; set; }
    [SerializableField] public int SampleRate { get; set; }

    public AudioAsset(AudioFile file, Codec codec, Func<Codec, int[]> parameterSelector)
    {
        Format = file.Format;
        SampleRate = file.SampleRate;
        AudioCodec = codec;
        
        var parameters = parameterSelector.Invoke(codec);
        switch (codec)
        {
            case Codec.NAC:
            {
                var nac = new NighthoggAudioCodec();
                // TODO: Load Nighthogg Audio Codec Parameters
                var stream = nac.Encode(file);
                var buffer = new byte[stream.Length];
                stream.Write(buffer);
                Data = buffer;
                break;
            }
            case Codec.RAW:
            {
                Data = file.Data;
                break;
            }
            case Codec.WAV:
            {
                var channels = Format is BufferFormat.Mono8 or BufferFormat.Mono16 ? 1 : 2;
                var bitsPerSample = Format is BufferFormat.Mono8 or BufferFormat.Stereo8 ? 8 : 16;
                var blockAlign = channels * (bitsPerSample >>> 3);
                var averageBytesPerSecond = SampleRate * blockAlign;

                
                var format = WaveFormat.CreateCustomFormat(
                    (WaveFormatEncoding) parameters[0],
                    SampleRate,
                    channels,
                    averageBytesPerSecond,
                    blockAlign,
                    bitsPerSample
                );
                using var stream = new MemoryStream();
                using var writer = new WaveFileWriter(stream, format);
                writer.Write(file.Data);
                Data = stream.ToArray();
                break;
            }
            case Codec.MP3:
            {
                var channels = Format is BufferFormat.Mono8 or BufferFormat.Mono16 ? 1 : 2;
                var bitsPerSample = Format is BufferFormat.Mono8 or BufferFormat.Stereo8 ? 8 : 16;
                var blockAlign = channels * (bitsPerSample >>> 3);
                var averageBytesPerSecond = SampleRate * blockAlign;

                var format = WaveFormat.CreateCustomFormat(
                    (WaveFormatEncoding) parameters[0],
                    SampleRate,
                    channels,
                    averageBytesPerSecond,
                    blockAlign,
                    bitsPerSample
                );

                using var stream = new MemoryStream();
                using var writer = new LameMP3FileWriter(stream, format, LAMEPreset.STANDARD);
                writer.Write(file.Data);
                Data = stream.ToArray();
                break;
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(codec), codec, null);
        }
    }

    public enum Codec
    {
        NAC = 0,
        RAW = 1,
        WAV = 2,
        MP3 = 3
    }
}