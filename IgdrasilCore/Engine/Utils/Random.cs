namespace IgdrasilEngine.Engine.Utils;

public class Random
{
    public static Random Shared { get; } = new();
    
    
    
    private ulong _state0, _state1;

    public Random() : this((ulong) DateTime.Now.Ticks) {}

    public Random(ulong seed)
    {
        _state0 = 4837684798579L * seed + 1209421199641L;
        _state1 = 8573465763479L * _state0 + seed;
    }

    public Random(ulong state0, ulong state1)
    {
        _state0 = state0;
        _state1 = state1;
    }

    public ulong NextULong()
    {
        var s0 = _state0;
        var s1 = _state1 ^ s0;

        _state0 = (s0 << 55 | s0 >> 9) ^ s1 ^ s1 << 14;
        _state1 = s1 << 36 | s1 >> 28;

        return _state0 + _state1;
    }
    public ulong NextULong(ulong range)
    {
        return NextULong() % range;
    }
    public ulong NextULong(ulong from, ulong to)
    {
        return from + NextULong(to - from);
    }
    
    public long NextLong()
    {
        return (long)NextULong();
    }
    public long NextLong(long range)
    {
        return long.Abs(NextLong() % range);
    }
    public long NextLong(long from, long to)
    {
        return from + NextLong(to - from);
    }

    public int NextInt()
    {
        var value = NextULong();
        return (int)(value ^ (value >> 32));
    }
    public int NextInt(int range)
    {
        return int.Abs(NextInt() % range);
    }
    public int NextInt(int from, int to)
    {
        return from + NextInt(to - from);
    }
    
    public uint NextUInt()
    {
        var value = NextULong();
        return (uint)(value ^ (value >> 32));
    }
    public uint NextUInt(uint range)
    {
        return NextUInt() % range;
    }
    public uint NextUInt(uint from, uint to)
    {
        return from + NextUInt(to - from);
    }

    public short NextShort()
    {
        var value = NextULong();
        return (short)(value ^ (value >> 48));
    }
    public ushort NextUShort()
    {
        var value = NextULong();
        return (ushort)(value ^ (value >> 48));
    }

    public sbyte NextSByte()
    {
        var value = NextULong();
        return (sbyte)(value ^ (value >> 56));
    }
    public byte NextByte()
    {
        var value = NextULong();
        return (byte)(value ^ (value >> 56));
    }
    
    public double NextDouble()
    {
        return (double) NextULong() / ulong.MaxValue;
    }
    public double NextDouble(double range)
    {
        return NextDouble() * range;
    }
    public double NextDouble(double from, double to)
    {
        return from + NextDouble(to - from);
    }
    
    public float NextFloat()
    {
        return (float) NextUInt() / uint.MaxValue;
    }
    public float NextFloat(float range)
    {
        return NextFloat() * range;
    }
    public float NextFloat(float from, float to)
    {
        return from + NextFloat(to - from);
    }
    
    public Half NextHalf()
    {
        return (Half) NextUShort() / (Half) ushort.MaxValue;
    }
    public Half NextHalf(Half range)
    {
        return NextHalf() * range;
    }
    public Half NextHalf(Half from, Half to)
    {
        return from + NextHalf(to - from);
    }

    public bool NextBool()
    {
        return (NextULong() & 1) == 1;
    }
}