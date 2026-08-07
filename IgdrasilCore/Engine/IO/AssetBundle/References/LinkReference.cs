using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References
{
    /// <summary>
    /// Ссылка на объект по его GUID
    /// </summary>
    public class LinkReference : IReference
    {
        /// <summary>
        /// GUID объекта
        /// </summary>
        [SerializableField] public Guid GUID { get; set; }
        /// <summary>
        /// Создает ссылку на объект по его GUID
        /// </summary>
        /// <param name="guid">GUID объекта</param>
        public LinkReference(Guid guid) => GUID = guid;

        /// <summary>
        /// Получает объект по его GUID
        /// </summary>
        /// <param name="type">Тип объекта для получения</param>
        /// <param name="deserialize">Функция для десериализации объекта по его GUID</param>
        /// <returns>Восстановленный объект</returns>
        public object? Get(Type type, Func<Guid, object> deserialize) =>
            typeof(Guid).IsAssignableFrom(type) ? GUID : deserialize.Invoke(GUID);

        /// <summary>
        /// Проверяет равенство двух ссылок по GUID
        /// </summary>
        /// <param name="other">Другая ссылка для сравнения</param>
        /// <returns>True, если ссылки равны, иначе False</returns>
        protected bool Equals(LinkReference other) => GUID.Equals(other.GUID);

        /// <summary>
        /// Переопределение метода Equals для сравнения ссылок
        /// </summary>
        /// <param name="obj">Другой объект для сравнения</param>
        /// <returns>True, если объекты равны, иначе False</returns>
        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((LinkReference)obj);
        }
        /// <summary>
        /// Переопределение метода GetHashCode для получения хэш-кода по GUID
        /// </summary>
        /// <returns>Хэш-код GUID</returns>
        public override int GetHashCode() => GUID.GetHashCode();
    }
}