namespace IgdrasilEngine.Engine.Utils.CRC;

public static class CRC16
{
    private static readonly ushort[] Table = new ushort[256];
    private const ushort Polynomial = 0x8005;

    static CRC16()
    {
        for (var i = 0; i < 256; i++)
        {
            var crc = (ushort)(i << 8);
            for (var j = 0; j < 8; j++)
            {
                if ((crc & 0x8000) != 0)
                    crc = (ushort)((crc << 1) ^ Polynomial);
                else
                    crc <<= 1;
            }

            Table[i] = crc;
        }
    }

    public static ushort Compute(byte[] bytes)
    {
        return bytes.Aggregate<byte, ushort>(0, (current, b) => (ushort)((current >> 8) ^ Table[(current ^ b) & 0xFF]));
    }
    public static ushort Compute(Stream stream)
    {
        ushort crc = 0;
        stream.Position = 0;
        for (var i = 0; i < stream.Length; i++)
            crc = (ushort)((crc >> 8) ^ Table[(crc ^ stream.ReadByte()) & 0xFF]);
        return crc;
    }
}