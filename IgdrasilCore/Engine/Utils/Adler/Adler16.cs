namespace IgdrasilEngine.Engine.Utils.Adler
{
    /// <summary>
    /// Реализация алгоритма контрольной суммы Adler-16
    /// </summary>
    public class Adler16
    {
        /// <summary>
        /// Простое число, используемое в алгоритме Adler-16
        /// </summary>
        private const ushort Adler16ModPrime = 251;
        /// <summary>
        /// Вычисляет контрольную сумму Adler-16 для заданного массива байтов
        /// </summary>
        /// <param name="bytes">Массив байтов для вычисления контрольной суммы</param>
        /// <returns>Контрольная сумма Adler-16</returns>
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
    
        /// <summary>
        /// Вычисляет контрольную сумму Adler-16 для заданного потока
        /// </summary>
        /// <param name="stream">Поток для вычисления контрольной суммы</param>
        /// <returns>Контрольная сумма Adler-16</returns>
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
}