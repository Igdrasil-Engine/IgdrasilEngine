namespace IgdrasilEngine.Engine.Utils.Adler;

public class Adler32
{
    private const uint Adler32ModPrime = 65521;
    public static uint Compute(byte[] bytes)
    {
        uint a = 1, b = 0;
        
        foreach (var val in bytes)
        {
            a = (a + val) % Adler32ModPrime;
            b = (b + a) % Adler32ModPrime;
        }
    
        return (b << 16) | a;
    }

    public static uint Compute(Stream stream)
    {
        stream.Position = 0;
        uint a = 1, b = 0;

        for (var i = 0; i < stream.Length; ++i)
        {
            a = (a + (uint)stream.ReadByte()) % Adler32ModPrime;
            b = (b + a) % Adler32ModPrime;
        }

        return (b << 16) | a;
    }
}