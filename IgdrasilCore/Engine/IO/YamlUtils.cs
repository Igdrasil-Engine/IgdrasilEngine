using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace IgdrasilEngine.Engine.IO
{
    /// <summary>
    /// Утилиты для работы с YAML сериализацией и десериализацией
    /// </summary>
    public static class YamlUtils
    {
        /// <summary>
        /// Сериализатор YAML
        /// </summary>
        private static readonly ISerializer Serializer = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .EnablePrivateConstructors()
            .Build();
        /// <summary>
        /// Десериализатор YAML
        /// </summary>
        private static readonly IDeserializer Deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .EnablePrivateConstructors()
            .Build();
        /// <summary>
        /// Сериализует объект в YAML строку
        /// </summary>
        /// <param name="value">Объект для сериализации</param>
        public static string Serialize(object value) => Serializer.Serialize(value);
        /// <summary>
        /// Десериализует YAML строку в объект указанного типа
        /// </summary>
        /// <param name="value">YAML строка для десериализации</param>
        /// <param name="type">Тип объекта для десериализации</param>
        /// <returns>Десериализованный объект</returns>
        public static object? Deserialize(string value, Type type) => Deserializer.Deserialize(value, type);
        /// <summary>
        /// Десериализует YAML строку в объект указанного типа
        /// </summary>
        /// <typeparam name="T">Тип объекта для десериализации</typeparam>
        /// <param name="value">YAML строка для десериализации</param>
        /// <returns>Десериализованный объект</returns>
        public static T Deserialize<T>(string value) => Deserializer.Deserialize<T>(value);
    }
}