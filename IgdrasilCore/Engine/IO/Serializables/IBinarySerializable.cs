namespace IgdrasilEngine.Engine.IO.Serializables
{
    /// <summary>
    /// Интерфейс для бинарной сериализации и десериализации объектов
    /// </summary>
    public interface IBinarySerializable
    {
        /// <summary>
        /// Сериализует объект в массив байтов
        /// </summary>
        /// <returns>Массив байтов, представляющий сериализованный объект</returns>
        byte[] Serialize();
        /// <summary>
        /// Десериализует объект из массива байтов
        /// </summary>
        /// <param name="data">Массив байтов для десериализации</param>
        void Deserialize(byte[] data);
    }
}