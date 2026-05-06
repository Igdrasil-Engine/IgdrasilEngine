using System.Text.RegularExpressions;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace GuidingTurtle.Utils
{
    public static partial class YamlHelper
    {
        private static readonly IDeserializer Deserializer;
        private static readonly ISerializer Serializer;

        static YamlHelper()
        {
            Deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .Build();
            Serializer = new SerializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .WithIndentedSequences()
                .Build();
        }

        /// <summary>
        /// Сериализует объект в YAML строку
        /// </summary>
        /// <param name="obj">Глобальный объект</param>
        /// <returns>Сериализованная YAML строка</returns>
        public static string SerializeToString(object obj) =>
            Serializer.Serialize(obj);


        /// <summary>
        /// Загружает YAML из строки
        /// </summary>
        public static Dictionary<string, object> LoadFromString(string yaml)
        {
            if (string.IsNullOrEmpty(yaml)) return new Dictionary<string, object>();
            return Deserializer.Deserialize<Dictionary<string, object>>(yaml) ?? [];
        }

        /// <summary>
        /// Загружает YAML из файла
        /// </summary>
        public static Dictionary<string, object> LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            string content = File.ReadAllText(filePath);
            return LoadFromString(content);
        }


        /// <summary>
        /// Извлекает YAML обрамленный тройным тире из текста и загружает его
        /// </summary>
        public static Dictionary<string, object> ExtractAndLoadFromText(ref string text, bool removeHeader = true)
        {
            if (string.IsNullOrEmpty(text)) return [];
            var match = ExtractYamlHeaderRegex().Match(text);
            if (!match.Success) return [];
            var yamlContent = match.Groups[1].Value;
            if (removeHeader) text = text.Remove(match.Index, match.Length);
            return LoadFromString(yamlContent);
        }

        /// <summary>
        ///  Регулярное выражение для извлечения YAML обрамленного тройным тире
        /// </summary>
        /// <returns>Регулярное выражение</returns>
        [GeneratedRegex(@"---\s*(.*?)\s*---", RegexOptions.Singleline)]
        private static partial Regex ExtractYamlHeaderRegex();
    }
}