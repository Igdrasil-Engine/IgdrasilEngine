using System.Text;
using YamlDotNet.Core.Tokens;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Network.Encryption;

public class RealTimePacketCipher : ICipher // RTPC-1 (Real Time Packet Cipher)
{
    private Random _random = null!;
    private ulong _index;
    public byte[] Key { get; private set; } = null!;

    public RealTimePacketCipher() => SetKey(GenerateKey(Random.Shared));

    public RealTimePacketCipher SetKey(byte[] key)
    {
        Key = key;
        _random = new Random(
            BitConverter.ToUInt64(key, 0),
            BitConverter.ToUInt64(key, 8)
        );
        _index = BitConverter.ToUInt64(key, 16);
        return this;
    }

    private byte Transform(byte data)
    {
        _index++;
        return (byte)(data ^ _random.NextByte());
    }
    
    public Stream Encrypt(Stream data)
    {
        var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream, Encoding.Default, true);
        using var reader = new BinaryReader(data, Encoding.Default, true);
        writer.Write(_index);
        for (var i = data.Position; i < data.Length; i++)
            writer.Write(Transform(reader.ReadByte()));
        
        writer.Flush();
        stream.Position = 0;
        return stream;
    }
    public Stream? Decrypt(Stream data)
    {
        var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream, Encoding.Default, true);
        using var reader = new BinaryReader(data, Encoding.Default, true);
        var index = reader.ReadUInt64();
        if (index < _index) return null;
        for (; _index < index; _index++)
            _random.NextByte();
        
        for (var i = data.Position; i < data.Length; i++)
            writer.Write(Transform(reader.ReadByte()));
        
        writer.Flush();
        stream.Position = 0;
        return stream;
    }

    public byte[] Encrypt(byte[] data)
    {
        var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream, Encoding.Default, true);
        writer.Write(_index);
        foreach (var b in data)
            writer.Write(Transform(b));
        
        writer.Flush();
        return stream.ToArray();
    }

    public byte[]? Decrypt(byte[] data)
    {
        var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream, Encoding.Default, true);
        var index = BitConverter.ToUInt64(data, 0);
        if (index < _index) return null;
        for (; _index < index; _index++)
            _random.NextByte();
        
        for (var i = 8; i < data.Length; i++)
            writer.Write(Transform(data[i]));
        
        writer.Flush();
        return stream.ToArray();
    }

    public static byte[] GenerateKey(Random random)
    {
        var key = new byte[24];
        for (var i = 0; i < key.Length; i++)
            key[i] = random.NextByte();
        return key;
    }
}