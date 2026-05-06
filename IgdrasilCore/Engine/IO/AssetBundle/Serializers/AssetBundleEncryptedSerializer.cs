using System.IO.Compression;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers
{
    /// <summary>
    /// Сериализатор AssetBundle с поддержкой шифрования AES
    /// </summary>
    public class AssetBundleEncryptedSerializer : AssetBundleCompressedSerializer
    {
        private readonly byte[] _key;
        private readonly byte[] _iv;

        /// <summary>
        /// Сериализатор AssetBundle с поддержкой шифрования AES
        /// </summary>
        /// <param name="key">Ключ шифрования AES</param>
        /// <param name="iv">Вектор инициализации AES</param>
        /// <param name="level">Уровень сжатия</param>
        /// <param name="method">Метод сжатия</param>
        public AssetBundleEncryptedSerializer(byte[] key,
            byte[] iv,
            CompressionLevel level,
            CompressionMethod method = CompressionMethod.Deflate) : base(level, method)
        {
            _key = key;
            _iv = iv;
        }

        /// <summary>
        /// Сериализует AssetBundle с шифрованием AES
        /// </summary>
        /// <param name="container">Контейнер AssetBundle для сериализации</param>
        /// <returns>Массив байт, представляющий зашифрованный сериализованный контейнер</returns>
        public override byte[] Serialize(AssetBundle container) =>
            EncryptionHelper.AesEncrypt(base.Serialize(container), _key, _iv);

        /// <summary>
        /// Десериализует зашифрованный массив байт в AssetBundle
        /// </summary>
        /// <param name="data">Массив байт, представляющий зашифрованный сериализованный контейнер</param>
        /// <returns>Десериализованный контейнер AssetBundle</returns>
        public override AssetBundle? Deserialize(byte[] data) => 
            base.Deserialize(EncryptionHelper.AesDecrypt(data, _key, _iv));
    }
}