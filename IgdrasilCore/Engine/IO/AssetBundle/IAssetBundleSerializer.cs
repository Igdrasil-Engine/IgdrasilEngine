namespace IgdrasilEngine.Engine.IO.AssetBundle
{
    /// <summary>
    /// Интерфейс для сериализаторов AssetBundle
    /// </summary>
    public interface IAssetBundleSerializer
    {
        /// <summary>
        /// Сериализовать AssetBundle в массив байт
        /// </summary>
        /// <param name="container">AssetBundle для сериализации</param>
        /// <returns>Массив байтов, представляющий сериализованный AssetBundle</returns>
        public byte[] Serialize(AssetBundle container);
        /// <summary>
        /// Десериализовать массив байт в AssetBundle
        /// </summary>
        /// <param name="data">Массив байтов для десериализации</param>
        /// <returns>Десериализованный AssetBundle или null, если десериализация не удалась</returns>
        public AssetBundle? Deserialize(byte[] data);
    }
}