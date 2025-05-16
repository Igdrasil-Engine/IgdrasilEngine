using System.Text;

namespace IgdrasilEngine.Engine.Utils;

public class BinaryWriterWithEndians : BinaryWriter
{
    public BinaryWriterWithEndians(Stream input) : base(input)
    {
    }

    public BinaryWriterWithEndians(Stream input, Encoding encoding) : base(input, encoding)
    {
    }

    public BinaryWriterWithEndians(Stream input, Encoding encoding, bool leaveOpen) : base(input, encoding, leaveOpen)
    {
    }

    public void WriteBE(short value) => WriteBE(BitConverter.GetBytes(value));

    public void WriteBE(int value) => WriteBE(BitConverter.GetBytes(value));

    public void WriteBE(long value) => WriteBE(BitConverter.GetBytes(value));

    public void WriteBE(ushort value) => WriteBE(BitConverter.GetBytes(value));

    public void WriteBE(uint value) => WriteBE(BitConverter.GetBytes(value));

    public void WriteBE(ulong value) => WriteBE(BitConverter.GetBytes(value));

    public void WriteBE(byte[] bytes)
    {
        var bytesToWrite = bytes.ToArray();
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytesToWrite);
        
        Write(bytesToWrite);
    }
}