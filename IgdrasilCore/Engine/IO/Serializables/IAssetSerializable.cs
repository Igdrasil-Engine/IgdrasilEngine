using IgdrasilEngine.Engine.IO.AssetBundle;

namespace IgdrasilEngine.Engine.IO.Serializables
{
    /// <summary>
    /// Интерфейс для сериализации и десериализации объектов в/из AssetBundle
    /// </summary>
    public interface IAssetSerializable
    {
        /// <summary>
        /// Сериализует объект в указанный блок данных AssetBundle
        /// </summary>
        /// <param name="block">Блок данных для записи</param>
        /// <param name="bundle">AssetBundle, к которому принадлежит блок</param>
        /// <param name="blocks">Словарь блоков данных для сериализации</param>
        void Serialize(BundleDataBlock block, AssetBundle.AssetBundle bundle, IDictionary<object, BundleDataBlock> blocks);
    
        /// <summary>
        /// Десериализует объект из указанного блока данных AssetBundle
        /// </summary>
        /// <param name="block">Блок данных для чтения</param>
        /// <param name="bundle">AssetBundle, к которому принадлежит блок</param>
        /// <param name="objects">Словарь объектов для десериализации</param>
        void Deserialize(BundleDataBlock block, AssetBundle.AssetBundle bundle, IDictionary<Guid, object> objects);
    }
}