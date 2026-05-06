using System.Security.Cryptography;
using System.Text;
using IgdrasilEngine.Engine.Utils.Adler;
using IgdrasilEngine.Engine.Utils.CRC;

namespace IgdrasilEngine.Engine.Utils
{
    public static class HashHelper
    {
        /// <summary>
        /// Генерирует SHA1 хеш от потока данных
        /// </summary>
        /// <param name="stream">Поток данных для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateSha1(Stream stream) => Convert.ToHexString(SHA1.HashData(stream));
        /// <summary>
        /// Генерирует SHA1 хеш от массива байт
        /// </summary>
        /// <param name="data">Массив байт для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateSha1(byte[] data) => Convert.ToHexString(SHA1.HashData(data));
        /// <summary>
        /// Генерирует SHA1 хеш от строки
        /// </summary>
        /// <param name="str">Строка для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateSha1(string str) => GenerateSha1(Encoding.UTF8.GetBytes(str));

        /// <summary>
        /// Генерирует SHA256 хеш от потока данных
        /// </summary>
        /// <param name="stream">Поток данных для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateSha256(Stream stream) => Convert.ToHexString(SHA256.HashData(stream));
        /// <summary>
        /// Генерирует SHA256 хеш от массива байт
        /// </summary>
        /// <param name="data">Массив байт для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateSha256(byte[] data) => Convert.ToHexString(SHA256.HashData(data));
        /// <summary>
        /// Генерирует SHA256 хеш от строки
        /// </summary>
        /// <param name="str">Строка для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateSha256(string str) => GenerateSha256(Encoding.UTF8.GetBytes(str));

        /// <summary>
        /// Генерирует SHA384 хеш от потока данных
        /// </summary>
        /// <param name="stream">Поток данных для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateSha384(Stream stream) => Convert.ToHexString(SHA384.HashData(stream));
        /// <summary>
        /// Генерирует SHA384 хеш от массива байт
        /// </summary>
        /// <param name="data">Массив байт для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateSha384(byte[] data) => Convert.ToHexString(SHA384.HashData(data));
        /// <summary>
        /// Генерирует SHA384 хеш от строки
        /// </summary>
        /// <param name="str">Строка для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateSha384(string str) => GenerateSha384(Encoding.UTF8.GetBytes(str));

        /// <summary>
        /// Генерирует SHA512 хеш от потока данных
        /// </summary>
        /// <param name="stream">Поток данных для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateSha512(Stream stream) => Convert.ToHexString(SHA512.HashData(stream));
        /// <summary>
        /// Генерирует SHA512 хеш от массива байт
        /// </summary>
        /// <param name="data">Массив байт для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateSha512(byte[] data) => Convert.ToHexString(SHA512.HashData(data));
        /// <summary>
        /// Генерирует SHA512 хеш от строки
        /// </summary>
        /// <param name="str">Строка для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateSha512(string str) => GenerateSha512(Encoding.UTF8.GetBytes(str));
    
        /// <summary>
        /// Генерирует MD5 хеш от потока данных
        /// </summary>
        /// <param name="stream">Поток данных для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateMd5(Stream stream) => Convert.ToHexString(MD5.HashData(stream));
        /// <summary>
        /// Генерирует MD5 хеш от массива байт
        /// </summary>
        /// <param name="data">Массив байт для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateMd5(byte[] data) => Convert.ToHexString(MD5.HashData(data));
        /// <summary>
        /// Генерирует MD5 хеш от строки
        /// </summary>
        /// <param name="str">Строка для хеширования</param>
        /// <returns>Хеш в виде строки</returns>
        public static string GenerateMd5(string str) => GenerateMd5(Encoding.UTF8.GetBytes(str));

        /// <summary>
        /// Генерирует CRC8 хеш от потока данных
        /// </summary>
        /// <param name="stream">Поток данных для хеширования</param>
        /// <returns>Хеш в виде байта</returns>
        public static byte GenerateCrc8(Stream stream) => CRC8.Compute(stream);
        /// <summary>
        /// Генерирует CRC8 хеш от массива байт
        /// </summary>
        /// <param name="data">Массив байт для хеширования</param>
        /// <returns>Хеш в виде байта</returns>
        public static byte GenerateCrc8(byte[] data) => CRC8.Compute(data);
        /// <summary>
        /// Генерирует CRC8 хеш от строки
        /// </summary>
        /// <param name="str">Строка для хеширования</param>
        /// <returns>Хеш в виде байта</returns>
        public static byte GenerateCrc8(string str) => GenerateCrc8(Encoding.UTF8.GetBytes(str));

        /// <summary>
        /// Генерирует CRC16 хеш от потока данных
        /// </summary>
        /// <param name="stream">Поток данных для хеширования</param>
        /// <returns>Хеш в виде ushort</returns>
        public static ushort GenerateCrc16(Stream stream) => CRC16.Compute(stream);
        /// <summary>
        /// Генерирует CRC16 хеш от массива байт
        /// </summary>
        /// <param name="data">Массив байт для хеширования</param>
        /// <returns>Хеш в виде ushort</returns>
        public static ushort GenerateCrc16(byte[] data) => CRC16.Compute(data);
        /// <summary>
        /// Генерирует CRC16 хеш от строки
        /// </summary>
        /// <param name="str">Строка для хеширования</param>
        /// <returns>Хеш в виде ushort</returns>
        public static ushort GenerateCrc16(string str) => GenerateCrc16(Encoding.UTF8.GetBytes(str));

        /// <summary>
        /// Генерирует CRC32 хеш от потока данных
        /// </summary>
        /// <param name="stream">Поток данных для хеширования</param>
        /// <returns>Хеш в виде uint</returns>
        public static uint GenerateCrc32(Stream stream) => CRC32.Compute(stream);
        /// <summary>
        /// Генерирует CRC32 хеш от массива байт
        /// </summary>
        /// <param name="data">Массив байт для хеширования</param>
        /// <returns>Хеш в виде uint</returns>
        public static uint GenerateCrc32(byte[] data) => CRC32.Compute(data);
        /// <summary>
        /// Генерирует CRC32 хеш от строки
        /// </summary>
        /// <param name="str">Строка для хеширования</param>
        /// <returns>Хеш в виде uint</returns>
        public static uint GenerateCrc32(string str) => GenerateCrc32(Encoding.UTF8.GetBytes(str));

        /// <summary>
        /// Генерирует Adler-16 хеш от потока данных
        /// </summary>
        /// <param name="stream">Поток данных для хеширования</param>
        /// <returns>Хеш в виде ushort</returns>
        public static ushort GenerateAdler16(Stream stream) => Adler16.Compute(stream);
        /// <summary>
        /// Генерирует Adler-16 хеш от массива байт
        /// </summary>
        /// <param name="data">Массив байт для хеширования</param>
        /// <returns>Хеш в виде ushort</returns>
        public static ushort GenerateAdler16(byte[] data) => Adler16.Compute(data);
        /// <summary>
        /// Генерирует Adler-16 хеш от строки
        /// </summary>
        /// <param name="str">Строка для хеширования</param>
        /// <returns>Хеш в виде ushort</returns>
        public static ushort GenerateAdler16(string str) => GenerateAdler16(Encoding.UTF8.GetBytes(str));
    
        /// <summary>
        /// Генерирует Adler-32 хеш от потока данных
        /// </summary>
        /// <param name="stream">Поток данных для хеширования</param>
        /// <returns>Хеш в виде uint</returns>
        public static uint GenerateAdler32(Stream stream) => Adler32.Compute(stream);
        /// <summary>
        /// Генерирует Adler-32 хеш от массива байт
        /// </summary>
        /// <param name="data">Массив байт для хеширования</param>
        /// <returns>Хеш в виде uint</returns>
        public static uint GenerateAdler32(byte[] data) => Adler32.Compute(data);
        /// <summary>
        /// Генерирует Adler-32 хеш от строки
        /// </summary>
        /// <param name="str">Строка для хеширования</param>
        /// <returns>Хеш в виде uint</returns>
        public static uint GenerateAdler32(string str) => GenerateAdler32(Encoding.UTF8.GetBytes(str));
    }
}