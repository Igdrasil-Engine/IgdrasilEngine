namespace IgdrasilEngine.Engine.IO.AssetBundle.References
{
    /// <summary>
    /// Пустая ссылка, всегда возвращающая null
    /// </summary>
    public class NullReference : IReference
    {
        /// <summary>
        /// Получить объект по ссылке
        /// </summary>
        /// <param name="type">Тип объекта для получения</param>
        /// <param name="deserialize">Функция для десериализации объекта по его GUID</param>
        /// <returns>Всегда возвращает null</returns>
        public object? Get(Type type, Func<Guid, object> deserialize) => null;
    }
}