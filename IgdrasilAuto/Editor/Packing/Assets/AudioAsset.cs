using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Audio;
using IgdrasilEngine.Engine.IO.Encoding;
using NAudio.Lame;
using NAudio.Wave;
using Silk.NET.OpenAL;

namespace IgdrasilAuto.Editor.Packing.Assets;

internal struct AudioAsset
{
    [SerializableField] public Codec AudioCodec { get; private set; }
    [SerializableField] public byte[] Data { get; private set; }
    [SerializableField] public int[] Parameters { get; private set; }

    public AudioAsset(AudioFile file, Codec codec, Func<Codec, int[]> parameterSelector)
    {
        AudioCodec = codec;
        
        Parameters = parameterSelector.Invoke(codec);
        switch (codec)
        {
            case Codec.NAC:
            {
                var nac = new NighthoggAudioCodec();
                var stream = nac.Encode(file);
                var buffer = new byte[stream.Length];
                stream.Write(buffer);
                Data = buffer;
                break;
            }
            case Codec.RAW:
            {
                using var steam = new MemoryStream();
                using var writer = new BinaryWriter(steam);
                writer.Write(Convert.ToInt32(file.Format));
                writer.Write(file.SampleRate);
                writer.Write(file.Data.Length);
                writer.Write(file.Data);
                Data = steam.ToArray();
                break;
            }
            case Codec.WAV:
            {
                var channels = file.Format is BufferFormat.Mono8 or BufferFormat.Mono16 ? 1 : 2;
                var bitsPerSample = file.Format is BufferFormat.Mono8 or BufferFormat.Stereo8 ? 8 : 16;
                var blockAlign = channels * (bitsPerSample >>> 3);
                var averageBytesPerSecond = file.SampleRate * blockAlign;

                
                var format = WaveFormat.CreateCustomFormat(
                    (WaveFormatEncoding) Parameters[0],
                    file.SampleRate,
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
                var channels = file.Format is BufferFormat.Mono8 or BufferFormat.Mono16 ? 1 : 2;
                var bitsPerSample = file.Format is BufferFormat.Mono8 or BufferFormat.Stereo8 ? 8 : 16;
                var blockAlign = channels * (bitsPerSample >>> 3);
                var averageBytesPerSecond = file.SampleRate * blockAlign;

                var format = WaveFormat.CreateCustomFormat(
                    (WaveFormatEncoding) Parameters[0],
                    file.SampleRate,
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

    public AudioFile Decode()
    {
        switch (AudioCodec)
        {
            case Codec.NAC:
            {
                var nic = new NighthoggAudioCodec();
                using var stream = new MemoryStream(Data);
                return nic.Decode(stream);
            }
            case Codec.RAW:
            {
                using var stream = new MemoryStream(Data);
                using var reader = new BinaryReader(stream);
                var format = (BufferFormat) Convert.ChangeType(reader.ReadInt32(), typeof(BufferFormat));
                var sampleRate = reader.ReadInt32();
                return new AudioFile(format, reader.ReadBytes(reader.ReadInt32()), sampleRate);
            }
            case Codec.WAV:
            case Codec.MP3:
            {
                using var stream = new MemoryStream(Data);
                return new AudioFile(stream);
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(AudioCodec), AudioCodec, null);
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