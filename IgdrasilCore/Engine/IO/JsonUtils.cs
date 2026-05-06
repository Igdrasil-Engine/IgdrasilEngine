using System.Text;
using Newtonsoft.Json;

namespace IgdrasilEngine.Engine.IO
{
    /// <summary>
    /// Утилиты для работы с JSON сериализацией и десериализацией
    /// </summary>
    public static class JsonUtils
    {
        /// <summary>
        /// Сериализует объект в JSON строку
        /// </summary>
        /// <param name="value">Объект для сериализации</param>
        /// <param name="prettyPrint">Флаг форматирования с отступами</param>
        /// <returns>JSON строка</returns>
        public static string Serialize(object? value, bool prettyPrint = false) =>
            JsonConvert.SerializeObject(value, Formatting.None, new JsonSerializerSettings
            {
                Formatting = prettyPrint ? Formatting.Indented : Formatting.None,
                NullValueHandling = NullValueHandling.Ignore
            });
        
        /// <summary>
        /// Сериализует объект в JSON байтовый массив
        /// </summary>
        /// <param name="value">Объект для сериализации</param>
        /// <param name="prettyPrint">Флаг форматирования с отступами</param>
        /// <returns>JSON байтовый массив</returns>
        public static byte[] SerializeToBytes(object? value, bool prettyPrint = false) => 
            Encoding.UTF8.GetBytes(Serialize(value, prettyPrint));

        /// <summary>
        /// Десериализует JSON строку в объект указанного типа
        /// </summary>
        /// <param name="value">JSON строка</param>
        /// <param name="type">Тип объекта для десериализации</param>
        /// <returns>Объект указанного типа</returns>
        public static object? Deserialize(string value, Type type) =>
            JsonConvert.DeserializeObject(value, type, new JsonSerializerSettings
            {
                ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor,
                NullValueHandling = NullValueHandling.Ignore
            });

        /// <summary>
        /// Десериализует JSON байтовый массив в объект указанного типа
        /// </summary>
        /// <param name="value">JSON байтовый массив</param>
        /// <param name="type">Тип объекта для десериализации</param>
        /// <returns>Объект указанного типа</returns>
        public static object? DeserializeFromBytes(byte[] value, Type type) => 
            Deserialize(Encoding.UTF8.GetString(value), type);

        /// <summary>
        /// Десериализует JSON строку в объект указанного типа
        /// </summary>
        /// <typeparam name="T">Тип объекта для десериализации</typeparam>
        /// <param name="value">JSON строка</param>
        /// <returns>Объект указанного типа</returns>
        public static T? Deserialize<T>(string value) =>
            JsonConvert.DeserializeObject<T>(value, new JsonSerializerSettings
            {
                ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor,
                NullValueHandling = NullValueHandling.Ignore
            });

        /// <summary>
        /// Десериализует JSON байтовый массив в объект указанного типа
        /// </summary>
        /// <typeparam name="T">Тип объекта для десериализации</typeparam>
        /// <param name="value">JSON байтовый массив</param>
        /// <returns>Объект указанного типа</returns>
        public static T? DeserializeFromBytes<T>(byte[] value) => 
            Deserialize<T>(Encoding.UTF8.GetString(value));
    }
}