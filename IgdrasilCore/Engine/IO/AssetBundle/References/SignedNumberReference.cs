using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References
{
    /// <summary>
    /// Представляет ссылку на знаковое числовое значение
    /// </summary>
    public class SignedNumberReference : IReference
    {
        /// <summary>
        /// Значение числа
        /// </summary>
        [SerializableField] public long Value { get; set; }
        /// <summary>
        /// Преобразует значение в int
        /// </summary>
        public int ToInt => (int) Value;
        /// <summary>
        /// Преобразует значение в long
        /// </summary>
        public short ToShort => (short) Value;
        /// <summary>
        /// Преобразует значение в byte
        /// </summary>
        public sbyte ToByte => (sbyte) Value;

        /// <summary>
        /// Инициализирует новый экземпляр <see cref="SignedNumberReference"/>
        /// </summary>
        /// <param name="value">Значение числа</param>
        public SignedNumberReference(long value) => Value = value;

        /// <summary>
        /// Получает значение ссылки, преобразованное к указанному типу
        /// </summary>
        /// <param name="type">Тип, в который нужно преобразовать значение</param>
        /// <param name="deserialize">Функция для десериализации объекта по его GUID (не используется в данном классе)</param>
        /// <returns>Значение, преобразованное в указанный тип</returns>
        public object Get(Type type, Func<Guid, object> deserialize)
        {
            if (typeof(DateTime) == type) return new DateTime(Value);
            if (typeof(TimeSpan) == type) return new TimeSpan(Value);
            return Convert.ChangeType(Value, type);
        }

        /// <summary>
        /// Сравнивает текущий объект с другим объектом того же типа.
        /// </summary>
        /// <param name="other">Другой объект для сравнения</param>
        /// <returns>True, если объекты равны, иначе False</returns>
        protected bool Equals(SignedNumberReference other) => Value == other.Value;

        /// <summary>
        /// Переопределяет метод Equals для сравнения с другим объектом.
        /// </summary>
        /// <param name="obj">Другой объект для сравнения</param>
        /// <returns>True, если объекты равны, иначе False</returns>
        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((SignedNumberReference)obj);
        }

        /// <summary>
        /// Переопределяет метод GetHashCode для получения хэш-кода объекта.
        /// </summary>
        /// <returns>Хэш-код объекта</returns>
        public override int GetHashCode() => Value.GetHashCode();
    }
}