namespace IgdrasilEngine.Engine.Utils.Adler
{
    public class Adler32
    {
        /// <summary>
        /// Модульное простое число, используемое в алгоритме Adler-32
        /// </summary>
        private const uint Adler32ModPrime = 65521;
        /// <summary>
        /// Вычисляет контрольную сумму Adler-32 для заданного массива байтов
        /// </summary>
        /// <param name="bytes">Массив байтов для вычисления контрольной суммы</param>
        /// <returns>Контрольная сумма Adler-32</returns>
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

        /// <summary>
        /// Вычисляет контрольную сумму Adler-32 для заданного потока
        /// </summary>
        /// <param name="stream">Поток для вычисления контрольной суммы</param>
        /// <returns>Контрольная сумма Adler-32</returns>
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
}