namespace IgdrasilEngine.Engine.Utils.CRC
{
    /// <summary>
    /// Вычисление CRC16
    /// </summary>
    public static class CRC16
    {
        /// <summary>
        /// Таблица предвычисленных значений CRC16
        /// </summary>
        private static readonly ushort[] Table = new ushort[256];
        /// <summary>
        /// Полином для вычисления CRC16
        /// </summary>
        private const ushort Polynomial = 0x8005;

        /// <summary>
        /// Статический конструктор для инициализации таблицы CRC16
        /// </summary>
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

        /// <summary>
        /// Вычисляет CRC16 для заданного массива байтов
        /// </summary>
        /// <param name="bytes">Массив байтов для вычисления CRC16</param>
        /// <returns>Вычисленное значение CRC16</returns>
        public static ushort Compute(byte[] bytes) => 
            bytes.Aggregate<byte, ushort>(0, (current, b) => (ushort)((current >> 8) ^ Table[(current ^ b) & 0xFF]));
    
        /// <summary>
        /// Вычисляет CRC16 для заданного потока
        /// </summary>
        /// <param name="stream">Поток данных для вычисления CRC16</param>
        /// <returns>Вычисленное значение CRC16</returns>
        public static ushort Compute(Stream stream)
        {
            ushort crc = 0;
            stream.Position = 0;
            for (var i = 0; i < stream.Length; i++)
                crc = (ushort)((crc >> 8) ^ Table[(crc ^ stream.ReadByte()) & 0xFF]);
            return crc;
        }
    }
}