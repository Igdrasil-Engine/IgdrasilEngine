namespace IgdrasilEngine.Engine.Utils.CRC;

public static class CRC32
{
    private static readonly uint[] Table = new uint[256];
    private const uint Polynomial = 0xEDB88320;

    static CRC32()
    {
        for (uint i = 0; i < Table.Length; i++)
        {
            var crc = i;
            for (var j = 0; j < 8; j++)
            {
                if ((crc & 1) != 0)
                    crc = (crc >> 1) ^ Polynomial;
                else
                    crc >>= 1;
            }
            Table[i] = crc;
        }
    }

    public static uint Compute(byte[] bytes)
    {
        var crc = bytes.Aggregate(0xFFFFFFFF, (current, b) => (current >> 8) ^ Table[(current ^ b) & 0xFF]);
        return ~crc;
    }
    public static uint Compute(Stream stream)
    {
        var crc = 0xFFFFFFFF;
        stream.Position = 0;
        for (var i = 0; i < stream.Length; i++)
            crc = (crc >> 8) ^ Table[(crc ^ stream.ReadByte()) & 0xFF];
        return ~crc;
    }
}
