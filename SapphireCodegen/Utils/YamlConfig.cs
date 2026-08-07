using System.Collections;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace SapphireCodegen.Utils
{
    /// <summary>
    /// Утилита для загрузки и парсинга YAML конфигурационных файлов
    /// Преобразует YAML в словарь строк и объектов для использования в шаблонах
    /// </summary>
    public static class YamlConfig
    {
        /// <summary>
        /// Загружает и парсит YAML конфигурацию из файла
        /// </summary>
        /// <param name="path">Путь к YAML файлу</param>
        /// <returns>Словарь параметров из YAML файла</returns>
        public static Dictionary<string, object> LoadFromFile(string path)
        {
            var yaml = File.ReadAllText(path);
            return FromYamlString(yaml);
        }

        /// <summary>
        /// Парсит YAML строку в словарь параметров
        /// </summary>
        /// <param name="yaml">YAML строка для парсинга</param>
        /// <returns>Словарь параметров из YAML строки</returns>
        public static Dictionary<string, object> FromYamlString(string yaml)
        {
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(UnderscoredNamingConvention.Instance) // опционально
                .Build();

            var obj = deserializer.Deserialize<object>(yaml);
            return ConvertNode(obj) as Dictionary<string, object> ?? new Dictionary<string, object>();
        }

        /// <summary>
        /// Рекурсивно конвертирует узлы YAML дерева в C# типы
        /// Преобразует словари, списки и примитивные типы
        /// </summary>
        /// <param name="node">Узел YAML дерева для конвертации</param>
        /// <returns>Конвертированный C# объект</returns>
        private static object ConvertNode(object node)
        {
            switch (node)
            {
                case IDictionary<object, object> dictObj:
                {
                    var dict = new Dictionary<string, object>();
                    foreach (var kv in dictObj)
                    {
                        var key = kv.Key?.ToString() ?? string.Empty;
                        dict[key] = ConvertNode(kv.Value);
                    }
                    return dict;
                }
                case IDictionary<string, object> dictStr:
                {
                    var dict = new Dictionary<string, object>();
                    foreach (var kv in dictStr)
                        dict[kv.Key] = ConvertNode(kv.Value);
                    return dict;
                }
                case IEnumerable list and not string:
                    return list.OfType<object>().Select(ConvertNode).ToList();
                default:
                    return node;
            }
        }
    }
}