namespace IgdrasilEngine.Engine.IO.AssetBundle
{
    /// <summary>
    /// Интерфейс для ссылок на объекты в AssetBundle
    /// </summary>
    public interface IReference
    {
        /// <summary>
        /// Получить объект по ссылке
        /// </summary>
        /// <param name="type">Тип объекта</param>
        /// <param name="deserialize">Функция для десериализации объекта по его идентификатору</param>
        /// <returns>Объект, на который ссылается ссылка, или null, если объект не найден</returns>
        public object? Get(Type type, Func<Guid, object> deserialize);
    }
}