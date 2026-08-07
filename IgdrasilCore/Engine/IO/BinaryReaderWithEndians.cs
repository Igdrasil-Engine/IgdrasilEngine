using System.Text;

namespace IgdrasilEngine.Engine.IO
{
    /// <summary>
    /// BinaryReader с поддержкой big-endian формата данных
    /// </summary>
    public class BinaryReaderWithEndians : BinaryReader
    {
        /// <summary>
        /// Инициализирует новый экземпляр BinaryReaderWithEndians
        /// </summary>
        /// <param name="input">Поток для чтения</param>
        public BinaryReaderWithEndians(Stream input) : base(input) {}

        /// <summary>
        /// Инициализирует новый экземпляр BinaryReaderWithEndians
        /// </summary>
        /// <param name="input">Поток для чтения</param>
        /// <param name="encoding">Кодировка</param>
        public BinaryReaderWithEndians(Stream input, Encoding encoding) : base(input, encoding) {}
        /// <summary>
        /// Инициализирует новый экземпляр BinaryReaderWithEndians
        /// </summary>
        /// <param name="input">Поток для чтения</param>
        /// <param name="encoding">Кодировка</param>
        /// <param name="leaveOpen">Оставлять поток открытым после завершения чтения</param>
        public BinaryReaderWithEndians(Stream input, Encoding encoding, bool leaveOpen) : base(input, encoding, leaveOpen) {}
    
        /// <summary>
        /// Читает 16-битное целое число в формате big-endian
        /// </summary>
        /// <returns>16-битное целое число</returns>
        public short ReadInt16BE() => 
            BitConverter.ToInt16(ReadBytesBE(sizeof(short)));

        /// <summary>
        /// Читает 32-битное целое число в формате big-endian
        /// </summary>
        /// <returns>32-битное целое число</returns>
        public int ReadInt32BE() => 
            BitConverter.ToInt32(ReadBytesBE(sizeof(int)));

        /// <summary>
        /// Читает 64-битное целое число в формате big-endian
        /// </summary>
        /// <returns>64-битное целое число</returns>
        public long ReadInt64BE() => 
            BitConverter.ToInt64(ReadBytesBE(sizeof(long)));

        /// <summary>
        /// Читает 16-битное беззнаковое целое число в формате big-endian
        /// </summary>
        /// <returns>16-битное беззнаковое целое число</returns>
        public ushort ReadUInt16BE() =>
            BitConverter.ToUInt16(ReadBytesBE(sizeof(ushort)));

        /// <summary>
        /// Читает 32-битное беззнаковое целое число в формате big-endian
        /// </summary>
        /// <returns>32-битное беззнаковое целое число</returns>
        public uint ReadUInt32BE() => 
            BitConverter.ToUInt32(ReadBytesBE(sizeof(uint)));

        /// <summary>
        /// Читает 64-битное беззнаковое целое число в формате big-endian
        /// </summary>
        /// <returns>64-битное беззнаковое целое число</returns>
        public ulong ReadUInt64BE() =>
            BitConverter.ToUInt64(ReadBytesBE(sizeof(ulong)));

        /// <summary>
        /// Читает массив байтов в формате big-endian
        /// </summary>
        /// <param name="bytesToRead">Количество байтов для чтения</param>
        /// <returns>Массив байтов</returns>
        public byte[] ReadBytesBE(int bytesToRead)
        {
            var bytesRead = base.ReadBytes(bytesToRead);

            if (BitConverter.IsLittleEndian)
                Array.Reverse(bytesRead);
        
            return bytesRead;
        }
    }
}