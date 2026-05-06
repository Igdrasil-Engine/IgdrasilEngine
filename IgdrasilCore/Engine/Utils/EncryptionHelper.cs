using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace IgdrasilEngine.Engine.Utils
{
    /// <summary>
    /// Хелпер для шифрования и дешифрования данных с использованием AES и RSA
    /// </summary>
    public static class EncryptionHelper
    {
        /// <summary>
        /// Соль для генерации ключа AES из слова
        /// </summary>
        private static readonly byte[] KeySalt = [53, 54, 44, 146, 235, 179, 131, 9];
        /// <summary>
        /// Соль для генерации вектора инициализации (IV) AES из слова
        /// </summary>
        private static readonly byte[] IVSalt = [254, 86, 189, 200, 236, 55, 44, 188];
        /// <summary>
        /// Генерирует ключ AES из заданного слова
        /// </summary>
        /// <param name="word">Слово для генерации ключа</param>
        /// <param name="keyBytes">Длина ключа в байтах</param>
        /// <returns>Сгенерированный ключ AES</returns>
        public static byte[] AesCreateKey(string word, [Range(16, 32)] int keyBytes = 32) => 
            AesCreateSequence(word, KeySalt, keyBytes);
        /// <summary>
        /// Генерирует вектор инициализации (IV) AES из заданного слова
        /// </summary>
        /// <param name="word">Слово для генерации вектора инициализации</param>
        /// <param name="keyBytes">Длина вектора инициализации в байтах</param>
        /// <returns>Сгенерированный вектор инициализации AES</returns>
        public static byte[] AesCreateIV(string word, [Range(16, 32)] int keyBytes = 32) => 
            AesCreateSequence(word, IVSalt, keyBytes);
        /// <summary>
        /// Генерирует последовательность байтов для ключа или вектора инициализации AES из слова и соли
        /// </summary>
        /// <param name="word">Слово для генерации последовательности</param>
        /// <param name="salt">Соль для генерации последовательности</param>
        /// <param name="keyBytes">Длина последовательности в байтах</param>
        /// <returns>Сгенерированная последовательность байтов</returns>
        private static byte[] AesCreateSequence(string word, byte[] salt, [Range(16, 32)] int keyBytes = 32)
        {
            const int iterations = 300;
            using var keyGenerator = new Rfc2898DeriveBytes(word, salt, iterations, HashAlgorithmName.SHA512);
            return keyGenerator.GetBytes(keyBytes);
        }
        /// <summary>
        /// Генерирует случайный ключ AES заданной длины
        /// </summary>
        /// <param name="keyBytes">Длина ключа в байтах</param>
        /// <returns>Сгенерированный ключ AES</returns>
        public static byte[] AesGenerateKey([Range(16, 32)] int keyBytes = 32)
        {
            using var aes = Aes.Create();
            aes.KeySize = keyBytes << 3;
            aes.GenerateKey();
            return aes.Key;
        }
        /// <summary>
        /// Генерирует случайный вектор инициализации (IV) AES заданной длины
        /// </summary>
        /// <param name="keyBytes">Длина вектора инициализации в байтах</param>
        /// <returns>Сгенерированный вектор инициализации AES</returns>
        public static byte[] AesGenerateIV([Range(16, 32)] int keyBytes = 32)
        {
            using var aes = Aes.Create();
            aes.KeySize = keyBytes << 3;
            aes.GenerateIV();
            return aes.IV;
        }
        /// <summary>
        /// Шифрует поток данных с использованием AES
        /// </summary>
        /// <param name="data">Поток данных для шифрования</param>
        /// <param name="key">Ключ AES</param>
        /// <param name="iv">Вектор инициализации AES</param>
        /// <returns>Зашифрованный поток данных</returns>
        public static Stream AesEncrypt(Stream data, byte[] key, byte[] iv)
        {
            using var aes = Aes.Create();
            aes.KeySize = key.Length << 3;
            aes.BlockSize = 128;
            aes.Padding = PaddingMode.Zeros;

            aes.Key = key;
            aes.IV = iv;

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            return PerformCryptography(data, encryptor);
        }
        /// <summary>
        /// Шифрует массив байтов с использованием AES
        /// </summary>
        /// <param name="data">Массив байтов для шифрования</param>
        /// <param name="key">Ключ AES</param>
        /// <param name="iv">Вектор инициализации AES</param>
        /// <returns>Зашифрованный массив байтов</returns>
        public static byte[] AesEncrypt(byte[] data, byte[] key, byte[] iv)
        {
            using var aes = Aes.Create();
            aes.KeySize = key.Length << 3;
            aes.BlockSize = 128;
            aes.Padding = PaddingMode.Zeros;

            aes.Key = key;
            aes.IV = iv;

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            return PerformCryptography(data, encryptor);
        }
        /// <summary>
        /// Дешифрует поток данных с использованием AES
        /// </summary>
        /// <param name="data">Поток данных для дешифрования</param>
        /// <param name="key">Ключ AES</param>
        /// <param name="iv">Вектор инициализации AES</param>
        /// <returns>Дешифрованный поток данных</returns>
        public static Stream AesDecrypt(Stream data, byte[] key, byte[] iv)
        {
            using var aes = Aes.Create();
            aes.KeySize = key.Length << 3;
            aes.BlockSize = 128;
            aes.Padding = PaddingMode.Zeros;

            aes.Key = key;
            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            return PerformCryptography(data, decryptor);
        }
        /// <summary>
        /// Дешифрует массив байтов с использованием AES
        /// </summary>
        /// <param name="data">Массив байтов для дешифрования</param>
        /// <param name="key">Ключ AES</param>
        /// <param name="iv">Вектор инициализации AES</param>
        /// <returns>Дешифрованный массив байтов</returns>
        public static byte[] AesDecrypt(byte[] data, byte[] key, byte[] iv)
        {
            using var aes = Aes.Create();
            aes.KeySize = key.Length << 3;
            aes.BlockSize = 128;
            aes.Padding = PaddingMode.Zeros;

            aes.Key = key;
            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            return PerformCryptography(data, decryptor);
        }

        /// <summary>
        /// Генерирует пару ключей RSA
        /// </summary>
        /// <param name="privateKey">Закрытый ключ RSA</param>
        /// <param name="publicKey">Открытый ключ RSA</param>
        /// <param name="keySize">Размер ключа в битах</param>
        public static void RsaGenerateKeys(out byte[] privateKey, out byte[] publicKey, [Range(64, 2048)] int keySize = 512)
        {
            using var rsa = RSA.Create(keySize << 3);
            privateKey = rsa.ExportRSAPrivateKey();
            publicKey = rsa.ExportRSAPublicKey();
        }
        /// <summary>
        /// Шифрует данные с использованием RSA
        /// </summary>
        /// <param name="data">Данные для шифрования</param>
        /// <param name="publicKey">Открытый ключ RSA</param>
        /// <param name="padding">Схема заполнения RSA</param>
        /// <param name="keySize">Размер ключа в битах</param>
        /// <returns>Зашифрованные данные</returns>
        public static byte[] RsaEncrypt(byte[] data, byte[] publicKey, RSAEncryptionPadding padding, [Range(64, 2048)] int keySize = 512)
        {
            using var rsa = RSA.Create(keySize << 3);
            rsa.ImportRSAPublicKey(publicKey, out _);
            return rsa.Encrypt(data, padding);
        }
        /// <summary>
        /// Дешифрует данные с использованием RSA
        /// </summary>
        /// <param name="data">Данные для дешифрования</param>
        /// <param name="privateKey">Закрытый ключ RSA</param>
        /// <param name="padding">Схема заполнения RSA</param>
        /// <param name="keySize">Размер ключа в битах</param>
        /// <returns>Дешифрованные данные</returns>
        public static byte[] RsaDecrypt(byte[] data, byte[] privateKey, RSAEncryptionPadding padding, [Range(64, 2048)] int keySize = 512)
        {
            using var rsa = RSA.Create(keySize << 3);
            rsa.ImportRSAPrivateKey(privateKey, out _);
            return rsa.Decrypt(data, padding);
        }
    
        /// <summary>
        /// Выполняет криптографическую операцию (шифрование/дешифрование)
        /// </summary>
        /// <param name="data">Данные для обработки</param>
        /// <param name="cryptoTransform">Криптографический трансформатор</param>
        /// <returns>Результат криптографической операции</returns>
        private static byte[] PerformCryptography(byte[] data, ICryptoTransform cryptoTransform)
        {
            using var ms = new MemoryStream();
            using var cryptoStream = new CryptoStream(ms, cryptoTransform, CryptoStreamMode.Write);
            cryptoStream.Write(data, 0, data.Length);
            cryptoStream.FlushFinalBlock();
            return ms.ToArray();
        }
        /// <summary>
        /// Выполняет криптографическую операцию (шифрование/дешифрование)
        /// </summary>
        /// <param name="data">Данные для обработки</param>
        /// <param name="cryptoTransform">Криптографический трансформатор</param>
        /// <returns>Результат криптографической операции</returns>
        private static Stream PerformCryptography(Stream data, ICryptoTransform cryptoTransform)
        {
            var ms = new MemoryStream();
            using var cryptoStream = new CryptoStream(ms, cryptoTransform, CryptoStreamMode.Write, true);
            data.CopyTo(cryptoStream);
            cryptoStream.FlushFinalBlock();
            return ms;
        }
    }
}