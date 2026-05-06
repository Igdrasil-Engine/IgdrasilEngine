using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References
{
    /// <summary>
    /// Представляет ссылку на беззнаковое числовое значение
    /// </summary>
    public class UnsignedNumberReference : IReference
    {
        /// <summary>
        /// Значение числа
        /// </summary>
        [SerializableField] public ulong Value { get; set; }
        /// <summary>
        /// Преобразует значение в uint
        /// </summary>
        public uint ToInt => (uint) Value;
        /// <summary>
        /// Преобразует значение в ushort
        /// </summary>
        public ushort ToShort => (ushort) Value;
        /// <summary>
        /// Преобразует значение в byte
        /// </summary>
        public byte ToByte => (byte) Value;

        /// <summary>
        /// Инициализирует новый экземпляр <see cref="UnsignedNumberReference"/>
        /// </summary>
        /// <param name="value">Значение числа</param>
        public UnsignedNumberReference(ulong value) => Value = value;

        /// <summary>
        /// Получает значение ссылки, преобразованное в указанный тип
        /// </summary>
        /// <param name="type">Тип, в который нужно преобразовать значение</param>
        /// <param name="deserialize">Функция для десериализации объекта по его GUID (не используется в данном классе)</param>
        /// <returns>Значение, преобразованное в указанный тип</returns>
        public object Get(Type type, Func<Guid, object> deserialize) =>
            Convert.ChangeType(Value, type);

        /// <summary>
        /// Сравнивает текущий объект с другим объектом того же типа
        /// </summary>
        /// <param name="other">Другой объект для сравнения</param>
        /// <returns>True, если объекты равны; в противном случае false</returns>
        protected bool Equals(UnsignedNumberReference other) => Value == other.Value;

        /// <summary>
        /// Переопределяет метод Equals для сравнения с другим объектом
        /// </summary>
        /// <param name="obj">Другой объект для сравнения</param>
        /// <returns>True, если объекты равны; в противном случае false</returns>
        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((UnsignedNumberReference)obj);
        }

        /// <summary>
        /// Переопределяет метод GetHashCode для получения хэш-кода объекта
        /// </summary>
        /// <returns>Хэш-код объекта</returns>
        public override int GetHashCode() => Value.GetHashCode();
    }
}