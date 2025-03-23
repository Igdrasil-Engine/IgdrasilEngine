namespace IgdrasilEngine.Engine.Utils.CRC;

public static class CRC8
{
    private static readonly byte[] Table = new byte[256];
    private const byte Polynomial = 0x07;

    static CRC8()
    {
        for (var i = 0; i < 256; i++)
        {
            var crc = (byte)i;
            for (var j = 0; j < 8; j++)
            {
                if ((crc & 0x80) != 0)
                    crc = (byte)((crc << 1) ^ Polynomial);
                else
                    crc <<= 1;
            }
            Table[i] = crc;
        }
    }

    public static byte Compute(byte[] bytes)
    {
        return bytes.Aggregate<byte, byte>(0, (current, b) => Table[current ^ b]);
    }
    public static byte Compute(Stream stream)
    {
        byte crc = 0;
        stream.Position = 0;
        for (var i = 0; i < stream.Length; i++)
            crc = Table[crc ^ stream.ReadByte()];
        return crc;
    }
}