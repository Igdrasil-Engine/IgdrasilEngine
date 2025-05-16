namespace IgdrasilEngine.Engine.Utils.Adler;

public class Adler16
{
    private const ushort Adler16ModPrime = 251;
    public static ushort Compute(byte[] bytes)
    {
        uint a = 1, b = 0;
        
        foreach (var val in bytes)
        {
            a = (a + val) % Adler16ModPrime;
            b = (b + a) % Adler16ModPrime;
        }
    
        return (ushort)((b << 8) | a);
    }

    public static ushort Compute(Stream stream)
    {
        stream.Position = 0;
        uint a = 1, b = 0;

        for (var i = 0; i < stream.Length; ++i)
        {
            a = (a + (uint)stream.ReadByte()) % Adler16ModPrime;
            b = (b + a) % Adler16ModPrime;
        }

        return (ushort)((b << 8) | a);
    }
}