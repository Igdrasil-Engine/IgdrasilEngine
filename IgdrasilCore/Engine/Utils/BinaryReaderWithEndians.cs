using System.Text;

namespace IgdrasilEngine.Engine.Utils;

public class BinaryReaderWithEndians : BinaryReader
{
    public BinaryReaderWithEndians(Stream input) : base(input)
    {
    }

    public BinaryReaderWithEndians(Stream input, Encoding encoding) : base(input, encoding)
    {
    }

    public BinaryReaderWithEndians(Stream input, Encoding encoding, bool leaveOpen) : base(input, encoding, leaveOpen)
    {
    }

    public short ReadInt16BE() => 
        BitConverter.ToInt16(ReadBytesBE(sizeof(short)));

    public int ReadInt32BE() => 
        BitConverter.ToInt32(ReadBytesBE(sizeof(int)));

    public long ReadInt64BE() => 
        BitConverter.ToInt64(ReadBytesBE(sizeof(long)));

    public ushort ReadUInt16BE() =>
        BitConverter.ToUInt16(ReadBytesBE(sizeof(ushort)));

    public uint ReadUInt32BE() => 
        BitConverter.ToUInt32(ReadBytesBE(sizeof(uint)));

    public ulong ReadUInt64BE() =>
        BitConverter.ToUInt64(ReadBytesBE(sizeof(ulong)));

    public byte[] ReadBytesBE(int bytesToRead)
    {
        var bytesRead = base.ReadBytes(bytesToRead);

        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytesRead);
        
        return bytesRead;
    }
}