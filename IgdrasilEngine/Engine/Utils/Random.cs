using IgdrasilEngine.Engine.Math.Curves;
using IgdrasilEngine.Engine.Math.Curves.Bezier;

namespace IgdrasilEngine.Engine.Utils;

public class Random
{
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

        _state0 = (s0 << 55 | s0 >> 64 - 55) ^ s1 ^ s1 << 14;
        _state1 = s1 << 36 | s1 >> 64 - 36;

        return _state0 + _state1;
    }
    public long NextLong()
    {
        return (long)NextULong();
    }

    public int NextInt()
    {
        var value = NextULong();
        return (int)(value ^ (value >> 32));
    }
    public uint NextUInt()
    {
        var value = NextULong();
        return (uint)(value ^ (value >> 32));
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
        return BitConverter.UInt64BitsToDouble(NextULong());
    }
    public float NextFloat()
    {
        return BitConverter.Int32BitsToSingle(NextInt());
    }
    public float NextNormalizedFloat()
    {
        return (float) NextUInt() / uint.MaxValue;
    }
    public Half NextHalf()
    {
        return BitConverter.Int16BitsToHalf(NextShort());
    }
    public float NextGaussian()
    {
        return BitConverter.Int32BitsToSingle(NextInt());
    }

    public float NextFloatByCurve(AnimationCurve curve)
    {
        var array = curve.GetProbabilityInverse(NextNormalizedFloat()).ToArray();
        return array.Length == 0 ? float.NaN : array[NextUInt() % array.Length];
    }
}