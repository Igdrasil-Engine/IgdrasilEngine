using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References
{
    /// <summary>
    /// Представляет ссылку на вещественное число
    /// </summary>
    public class RealNumberReference : IReference
    {
        /// <summary>
        /// Вещественное число
        /// </summary>
        [SerializableField] public double Value { get; set; }
        /// <summary>
        /// Преобразует значение в тип float
        /// </summary>
        public float ToFloat => (float) Value;
        /// <summary>
        /// Преобразует значение в тип Half
        /// </summary>
        public Half ToHalf => (Half) Value;

        /// <summary>
        /// Инициализирует ссылку на вещественное число
        /// </summary>
        /// <param name="value">Вещественное число</param>
        public RealNumberReference(double value) => Value = value;

        /// <summary>
        /// Получает значение ссылки, преобразованное в указанный тип
        /// </summary>
        /// <param name="type">Тип, в который нужно преобразовать значение</param>
        /// <param name="deserialize">Функция для десериализации объекта по его GUID (не используется в данном классе)</param>
        /// <returns>Значение, преобразованное в указанный тип</returns>
        public object Get(Type type, Func<Guid, object> deserialize) =>
            Convert.ChangeType(Value, type);

        /// <summary>
        /// Проверяет равенство с другим объектом RealNumberReference
        /// </summary>
        /// <param name="other">Другой объект для сравнения</param>
        /// <returns>True, если объекты равны, иначе False</returns>
        protected bool Equals(RealNumberReference other) => Value.Equals(other.Value);

        /// <summary>
        /// Проверяет равенство с другим объектом
        /// </summary>
        /// <param name="obj">Другой объект для сравнения</param>
        /// <returns>True, если объекты равны, иначе False</returns>
        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((RealNumberReference)obj);
        }
        /// <summary>
        /// Получает хэш-код объекта
        /// </summary>
        /// <returns>Хэш-код объекта</returns>
        public override int GetHashCode() => Value.GetHashCode();
    }
}