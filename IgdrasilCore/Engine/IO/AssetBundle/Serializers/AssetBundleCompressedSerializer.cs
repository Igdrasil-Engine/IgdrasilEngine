using System.IO.Compression;
using IgdrasilEngine.Engine.Utils.Compression;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers
{
    /// <summary>
    /// Сериализатор AssetBundle с поддержкой сжатия данных
    /// </summary>
    public class AssetBundleCompressedSerializer : AssetBundleBinarySerializer
    {
        /// <summary>
        /// Уровень сжатия данных
        /// </summary>
        public CompressionLevel Level;
        /// <summary>
        /// Метод сжатия данных
        /// </summary>
        public CompressionMethod Method;

        /// <summary>
        /// Сериализатор AssetBundle с поддержкой сжатия данных
        /// </summary>
        /// <param name="level">Уровень сжатия</param>
        /// <param name="method">Метод сжатия</param>
        public AssetBundleCompressedSerializer(CompressionLevel level,
            CompressionMethod method = CompressionMethod.Deflate)
        {
            Level = level;
            Method = method;
        }

        /// <summary>
        /// Сериализует AssetBundle с применением сжатия
        /// </summary>
        /// <param name="container">Контейнер AssetBundle для сериализации</param>
        /// <returns>Массив байт, представляющий сжатый сериализованный контейнер</returns>
        public override byte[] Serialize(AssetBundle container) => 
            CompressionHelper.Compress(base.Serialize(container), Level, Method);

        /// <summary>
        /// Десериализует сжатый массив байт в AssetBundle
        /// </summary>
        /// <param name="data">Массив байт, представляющий сжатый сериализованный контейнер</param>
        /// <returns>Десериализованный контейнер AssetBundle</returns>
        public override AssetBundle? Deserialize(byte[] data) => 
            base.Deserialize(CompressionHelper.Decompress(data, Method));
    }
}