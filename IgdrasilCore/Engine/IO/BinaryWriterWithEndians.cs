using System.Text;

namespace IgdrasilEngine.Engine.IO
{
    /// <summary>
    /// BinaryWriter с поддержкой big-endian формата данных
    /// </summary>
    public class BinaryWriterWithEndians : BinaryWriter
    {
        /// <summary>
        /// Инициализирует BinaryWriter с поддержкой big-endian формата данных
        /// </summary>
        /// <param name="input">Поток для записи</param>
        public BinaryWriterWithEndians(Stream input) : base(input) {}

        /// <summary>
        /// Инициализирует BinaryWriter с поддержкой big-endian формата данных
        /// </summary>
        /// <param name="input">Поток для записи</param>
        /// <param name="encoding">Кодировка</param>
        public BinaryWriterWithEndians(Stream input, Encoding encoding) : base(input, encoding) {}
    
        /// <summary>
        /// Инициализирует BinaryWriter с поддержкой big-endian формата данных
        /// </summary>
        /// <param name="input">Поток для записи</param>
        /// <param name="encoding">Кодировка</param>
        /// <param name="leaveOpen">Оставлять поток открытым после завершения записи</param>
        public BinaryWriterWithEndians(Stream input, Encoding encoding, bool leaveOpen) : base(input, encoding, leaveOpen) {}

        /// <summary>
        /// Записывает значение в big-endian формате
        /// </summary>
        /// <param name="value">Значение для записи</param>
        public void WriteBE(short value) => WriteBE(BitConverter.GetBytes(value));

        /// <summary>
        /// Записывает значение в big-endian формате
        /// </summary>
        /// <param name="value">Значение для записи</param>
        public void WriteBE(int value) => WriteBE(BitConverter.GetBytes(value));

        /// <summary>
        /// Записывает значение в big-endian формате
        /// </summary>
        /// <param name="value">Значение для записи</param>
        public void WriteBE(long value) => WriteBE(BitConverter.GetBytes(value));

        /// <summary>
        /// Записывает значение в big-endian формате
        /// </summary>
        /// <param name="value">Значение для записи</param>
        public void WriteBE(ushort value) => WriteBE(BitConverter.GetBytes(value));

        /// <summary>
        /// Записывает значение в big-endian формате
        /// </summary>
        /// <param name="value">Значение для записи</param>
        public void WriteBE(uint value) => WriteBE(BitConverter.GetBytes(value));

        /// <summary>
        /// Записывает значение в big-endian формате
        /// </summary>
        /// <param name="value">Значение для записи</param>
        public void WriteBE(ulong value) => WriteBE(BitConverter.GetBytes(value));

        /// <summary>
        /// Записывает массив байтов в big-endian формате
        /// </summary>
        /// <param name="bytes">Массив байтов для записи</param>
        public void WriteBE(byte[] bytes)
        {
            var bytesToWrite = bytes.ToArray();
            if (BitConverter.IsLittleEndian)
                Array.Reverse(bytesToWrite);
        
            Write(bytesToWrite);
        }
    }
}