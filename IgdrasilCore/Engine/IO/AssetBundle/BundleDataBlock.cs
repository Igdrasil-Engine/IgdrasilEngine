using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO.AssetBundle
{
    /// <summary>
    /// Блок данных в AssetBundle
    /// </summary>
    public class BundleDataBlock
    {
        /// <summary>
        /// Уникальный идентификатор блока данных
        /// </summary>
        [SerializableField] public Guid GUID { get; set; }
        /// <summary>
        /// Тип блока данных
        /// </summary>
        [SerializableField] public string Type { get; set; }
        /// <summary>
        /// Ссылки на данные внутри блока
        /// </summary>
        [SerializableField] public Dictionary<string, IReference> References { get; } = [];

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BundleDataBlock"/>
        /// </summary>
        /// <param name="guid">Уникальный идентификатор блока данных</param>
        /// <param name="type">Тип блока данных</param>
        public BundleDataBlock(Guid guid, string type)
        {
            GUID = guid;
            Type = type;
        }
    }
}