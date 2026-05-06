namespace IgdrasilEngine.Engine.Utils.CRC
{
    /// <summary>
    /// Вычисление CRC8 контрольной суммы
    /// </summary>
    public static class CRC8
    {
        /// <summary>
        /// Таблица предвычисленных значений CRC8
        /// </summary>
        private static readonly byte[] Table = new byte[256];
        /// <summary>
        /// Полином для CRC8
        /// </summary>
        private const byte Polynomial = 0x07;

        /// <summary>
        /// Статический конструктор для инициализации таблицы CRC8
        /// </summary>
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
        /// <summary>
        /// Вычисляет CRC8 контрольную сумму для заданного массива байтов
        /// </summary>
        /// <param name="bytes">Массив байтов для вычисления CRC8</param>
        /// <returns>Вычисленное значение CRC8</returns>
        public static byte Compute(byte[] bytes) => 
            bytes.Aggregate<byte, byte>(0, (current, b) => Table[current ^ b]);
    
        /// <summary>
        /// Вычисляет CRC8 контрольную сумму для данных в потоке
        /// </summary>
        /// <param name="stream">Поток данных для вычисления CRC8</param>
        /// <returns>Вычисленное значение CRC8</returns>
        public static byte Compute(Stream stream)
        {
            byte crc = 0;
            stream.Position = 0;
            for (var i = 0; i < stream.Length; i++)
                crc = Table[crc ^ stream.ReadByte()];
            return crc;
        }
    }
}