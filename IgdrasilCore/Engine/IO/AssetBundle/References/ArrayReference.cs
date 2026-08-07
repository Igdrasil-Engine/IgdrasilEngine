using System.Collections;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References
{
    /// <summary>
    /// Ссылка на массив или коллекцию объектов в AssetBundle
    /// </summary>
    public class ArrayReference : IReference
    {
        /// <summary>
        /// Список ссылок на объекты в массиве или коллекции
        /// </summary>
        [SerializableField] public List<IReference> References { get; }
        /// <summary>
        /// Создать новую ссылку на массив или коллекцию
        /// </summary>
        /// <param name="references">Список ссылок на объекты</param>
        public ArrayReference(List<IReference> references) => References = references;
        /// <summary>
        /// Создать новую ссылку на пустой массив или коллекцию
        /// </summary>
        public ArrayReference() : this([]) { }
        /// <summary>
        /// Получить объект по ссылке
        /// </summary>
        /// <param name="type">Тип объекта для получения</param>
        /// <param name="deserialize">Функция для десериализации объекта по его GUID</param>
        /// <returns>Восстановленный объект</returns>
        public object? Get(Type type, Func<Guid, object> deserialize)
        {
            if (type.IsArray)
            {
                var array = References.Select(reference => reference.Get(type.GetElementType()!, deserialize)).ToArray();
                var wrappedArray = Array.CreateInstance(type.GetElementType()!, array.Length);
                array.CopyTo(wrappedArray, 0);
                return wrappedArray;
            }

            if (typeof(IList).IsAssignableFrom(type))
            {
                var list = (IList?)Activator.CreateInstance(type, true);
                foreach (var o in References.Select(reference => 
                             reference.Get(type.GenericTypeArguments[0], deserialize)))
                    list?.Add(o);
                return list;
            }

            if (typeof(IDictionary).IsAssignableFrom(type))
            {
                var t = typeof(KeyValuePair<,>).MakeGenericType(type.GenericTypeArguments);
                var dictionary = (IDictionary?)Activator.CreateInstance(type, true);
                References.ForEach(reference =>
                {
                    var obj = reference.Get(t, deserialize);
                    var key = obj?.GetType().GetField("key", MemberType.AllInstance)?.GetValue(obj);
                    if (key == null) return;
                    var value = obj?.GetType().GetField("value", MemberType.AllInstance)?.GetValue(obj);
                    dictionary?.Add(key, value);
                });
                return dictionary;
            }

            return null;
        }
        /// <summary>
        /// Проверяет равенство с другим ArrayReference
        /// </summary>
        /// <param name="other">Другой ArrayReference для сравнения</param>
        /// <returns>True, если ссылки равны, иначе False</returns>
        protected bool Equals(ArrayReference other) => References.Equals(other.References);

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
            return Equals((ArrayReference)obj);
        }
        /// <summary>
        /// Получает хеш-код объекта
        /// </summary>
        /// <returns>Хеш-код объекта</returns>
        public override int GetHashCode() => References.GetHashCode();
    }
}