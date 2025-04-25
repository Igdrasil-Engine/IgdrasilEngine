using System.IO.Compression;
using IgdrasilEngine.Engine.Audio;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;
using Silk.NET.OpenAL;
using static System.Text.Encoding;

namespace IgdrasilEngine.Engine.IO.Codecs;

public class NighthoggAudioCodec
{
    public const string FormatName = "nha";
    private static readonly byte[] Verifier = UTF8.GetBytes(FormatName).ToArray();
    
    public CompressionHelper.CompressionMethod Method { get; set; } = CompressionHelper.CompressionMethod.Deflate;
    public byte[] Encode(AudioFile audio)
    {
        var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(Verifier);
        writer.Write(audio.SampleRate);
        writer.Write(audio.Format is BufferFormat.Mono8 or BufferFormat.Mono16 ? 1 : 2);
        writer.Write(audio.Format is BufferFormat.Mono8 or BufferFormat.Stereo8 ? 8 : 16);
        writer.Write(audio.Data.Length);
        
        // TODO: Encoding

        
        return CompressionHelper.Compress(stream.ToArray(), CompressionLevel.Optimal, Method);
    }

    public AudioFile Decode(byte[] audioData)
    { 
        using var stream = new MemoryStream(CompressionHelper.Decompress(audioData, Method));
        using var reader = new BinaryReader(stream);
        if (Verifier.Any(v => reader.ReadByte() != v))
            throw new FormatException("Codec signature mismatch!");
        
        var sampleRate = reader.ReadInt32();
        var channels = reader.ReadInt32();
        var bitsPerSample = reader.ReadInt32();
        var size = reader.ReadInt32();
        var data = new byte[size];
        
        // TODO: Decoding
        
        
        
        var format = channels switch
        {
            1 => bitsPerSample == 8 ? BufferFormat.Mono8 : BufferFormat.Mono16,
            2 => bitsPerSample == 8 ? BufferFormat.Stereo8 : BufferFormat.Stereo16,
            _ => throw new FormatException("Audio format is not supported!")
        };
        return new AudioFile(format, data, sampleRate);
    }
    
    
    private static void WriteDataWithShift(BinaryWriter stream, 
        long value, int shift, ref long buff, ref int pos)
    {
        buff |= value << pos;
        pos += shift;
        while (pos >= 8)
        {
            stream.Write((byte)(buff & 0b1111_1111));
            buff >>>= 8;
            pos -= 8;
        }
        
        // stream.Write(BitConverter.GetBytes(value));
    }
    private static long ReadDataOfSize(BinaryReader stream,
        int size, ref long buff, ref int pos)
    {
        while (pos < size)
        {
            buff |= (uint)(stream.ReadByte() << pos);
            pos += 8;
        }
        var value = buff & ((1 << size) - 1);
        buff >>>= size;
        pos -= size;
        return value;
        
        // var data = new byte[8];
        // stream.Read(data);
        // return BitConverter.ToInt64(data, 0);
    }
}