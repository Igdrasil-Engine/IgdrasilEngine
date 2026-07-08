namespace DotJava;

public sealed class JavaBytecodeReader
{
    private readonly ReadOnlyMemory<byte> _code;

    public JavaBytecodeReader(ReadOnlyMemory<byte> code)
    {
        _code = code;
    }

    public int Offset { get; private set; }

    public bool EndOfStream => Offset >= _code.Length;

    public byte ReadU1() => _code.Span[Offset++];

    public sbyte ReadS1() => unchecked((sbyte)ReadU1());

    public ushort ReadU2()
    {
        var b1 = ReadU1();
        var b2 = ReadU1();
        return (ushort)((b1 << 8) | b2);
    }

    public short ReadS2() => unchecked((short)ReadU2());

    public int ReadS4()
    {
        var b1 = ReadU1();
        var b2 = ReadU1();
        var b3 = ReadU1();
        var b4 = ReadU1();
        return (b1 << 24) | (b2 << 16) | (b3 << 8) | b4;
    }

    public void Skip(int byteCount) => Offset += byteCount;

    public void AlignTo4BytesFromMethodStart()
    {
        var padding = (4 - (Offset & 3)) & 3;
        Offset += padding;
    }
}
