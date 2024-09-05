using IgdrasilEngine.Engine.Audio;
using Silk.NET.OpenAL;
using static System.Text.Encoding;

namespace IgdrasilEngine.Engine.IO.Encoding;

public class NighthoggAudioCodec
{
    public const string FormatName = "nha";
    private static readonly byte[] Verifier = UTF8.GetBytes(FormatName).ToArray();

    public Stream Encode(AudioFile audio)
    {
        var stream = new MemoryStream();
        stream.Write(Verifier);
        stream.Write(BitConverter.GetBytes(audio.SampleRate));
        
        var channels = audio.Format is BufferFormat.Mono8 or BufferFormat.Mono16 ? 1 : 2;
        stream.Write(BitConverter.GetBytes(channels));
        
        var bitsPerSample = audio.Format is BufferFormat.Mono8 or BufferFormat.Stereo8 ? 8 : 16;
        stream.Write(BitConverter.GetBytes(bitsPerSample));
        
        stream.Write(BitConverter.GetBytes(audio.Data.Length));
        
        // TODO: Encoding
        
        return stream;
    }

    public AudioFile Decode(Stream stream)
    {
        if (Verifier.Any(v => stream.ReadByte() != v))
            throw new FormatException("Codec signature mismatch!");
        
        var buffer = new byte[4];
        stream.Read(buffer, 0, 4);
        var sampleRate = BitConverter.ToInt32(buffer, 0);
        
        stream.Read(buffer, 0, 4);
        var channels = BitConverter.ToInt32(buffer, 0);
        
        stream.Read(buffer, 0, 4);
        var bitsPerSample = BitConverter.ToInt32(buffer, 0);
        
        stream.Read(buffer, 0, 4);
        var size = BitConverter.ToInt32(buffer, 0);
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
    
    
    private static void WriteDataWithShift(MemoryStream stream, 
        long value, int shift, ref long buff, ref int pos)
    {
        buff |= value << pos;
        pos += shift;
        while (pos >= 8)
        {
            stream.WriteByte((byte)(buff & 0b1111_1111));
            buff >>>= 8;
            pos -= 8;
        }
        
        // stream.Write(BitConverter.GetBytes(value));
    }
    private static long ReadDataOfSize(Stream stream,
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