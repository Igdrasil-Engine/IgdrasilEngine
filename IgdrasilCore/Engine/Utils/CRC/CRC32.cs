namespace IgdrasilEngine.Engine.Utils.CRC
{
    /// <summary>
    /// Вычисление CRC32 контрольной суммы
    /// </summary>
    public static class CRC32
    {
        /// <summary>
        /// Таблица предвычисленных значений CRC32
        /// </summary>
        private static readonly uint[] Table = new uint[256];
        /// <summary>
        /// Полином для вычисления CRC32
        /// </summary>
        private const uint Polynomial = 0xEDB88320;

        /// <summary>
        /// Статический конструктор для инициализации таблицы CRC32
        /// </summary>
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

        /// <summary>
        /// Вычисляет CRC32 контрольную сумму для заданного массива байтов
        /// </summary>
        /// <param name="bytes">Массив байтов для вычисления CRC32</param>
        /// <returns>Вычисленное значение CRC32</returns>
        public static uint Compute(byte[] bytes) => 
            ~bytes.Aggregate(0xFFFFFFFF, (current, b) => (current >> 8) ^ Table[(current ^ b) & 0xFF]);
    
        /// <summary>
        /// Вычисляет CRC32 контрольную сумму для данных в потоке
        /// </summary>
        /// <param name="stream">Поток данных для вычисления CRC32</param>
        /// <returns>Вычисленное значение CRC32</returns>
        public static uint Compute(Stream stream)
        {
            var crc = 0xFFFFFFFF;
            stream.Position = 0;
            for (var i = 0; i < stream.Length; i++)
                crc = (crc >> 8) ^ Table[(crc ^ stream.ReadByte()) & 0xFF];
            return ~crc;
        }
    }
}
