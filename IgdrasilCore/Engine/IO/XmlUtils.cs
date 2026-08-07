using System.Text;
using System.Xml.Serialization;

namespace IgdrasilEngine.Engine.IO
{
    /// <summary>
    /// Утилиты для сериализации и десериализации XML
    /// </summary>
    public static class XmlUtils
    {
        /// <summary>
        /// Сериализует объект в XML строку
        /// </summary>
        /// <param name="value">Объект для сериализации</param>
        /// <param name="overrides">Переопределения атрибутов XML</param>
        /// <returns>Строка с XML представлением объекта</returns>
        public static string Serialize(object value, XmlAttributeOverrides? overrides = null)
        {
            var serializer = new XmlSerializer(value.GetType(), overrides);
            using var stream = new MemoryStream();
            serializer.Serialize(stream, value);
            stream.Position = 0;

            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
        /// <summary>
        /// Десериализует XML строку в объект указанного типа
        /// </summary>
        /// <param name="value">XML строка для десериализации</param>
        /// <param name="type">Тип объекта для десериализации</param>
        /// <param name="overrides">Переопределения атрибутов XML</param>
        /// <returns>Десериализованный объект</returns>
        public static object? Deserialize(string value, Type type, XmlAttributeOverrides? overrides = null)
        {
            var serializer = new XmlSerializer(type, overrides);
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(value));
            stream.Position = 0;
            return serializer.Deserialize(stream);
        }
        /// <summary>
        /// Десериализует XML строку в объект указанного типа
        /// </summary>
        /// <typeparam name="T">Тип объекта для десериализации</typeparam>
        /// <param name="value">XML строка для десериализации</param>
        /// <param name="overrides">Переопределения атрибутов XML</param>
        /// <returns>Десериализованный объект</returns>
        public static T? Deserialize<T>(string value, XmlAttributeOverrides? overrides = null) => 
            (T?) Deserialize(value, typeof(T), overrides);
    }
}