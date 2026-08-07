using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Utils.Compression;
using static System.Text.Encoding;
using Convert = System.Convert;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References
{
    /// <summary>
    /// Строковая ссылка для сериализации простых типов данных
    /// </summary>
    public class StringReference : IReference
    {
        /// <summary>
        /// Значение строки
        /// </summary>
        [SerializableField] public string Value { get; set; }

        /// <summary>
        /// Инициализирует строковую ссылку
        /// </summary>
        /// <param name="value">Значение строки</param>
        public StringReference(string value) => Value = value;

        /// <summary>
        /// Получает значение ссылки, десериализованное в указанный тип
        /// </summary>
        /// <param name="type">Тип, в который нужно преобразовать значение</param>
        /// <param name="deserialize">Функция для десериализации объекта по его GUID (не используется в данном классе)</param>
        /// <returns>Значение, преобразованное в указанный тип</returns>
        public object? Get(Type type, Func<Guid, object> deserialize)
        {
            if (typeof(byte[]).IsAssignableFrom(type)) 
                return CompressionHelper.DeflateDecompress(Convert.FromBase64String(Value));
            if (typeof(Enum).IsAssignableFrom(type)) 
                return Enum.Parse(type, Value);
            if (typeof(Type) == type) 
                return Type.GetType(UTF8.GetString(Convert.FromBase64String(Value)));
            return Value;
        }

        /// <summary>
        /// Проверяет равенство с другим объектом
        /// </summary>
        /// <param name="other">Другой объект для сравнения</param>
        /// <returns>True, если объекты равны, иначе False</returns>
        protected bool Equals(StringReference other) => Value == other.Value;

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
            return Equals((StringReference)obj);
        }
        /// <summary>
        /// Получает хэш-код объекта
        /// </summary>
        /// <returns>Хэш-код объекта</returns>
        public override int GetHashCode() => Value.GetHashCode();
    }
}