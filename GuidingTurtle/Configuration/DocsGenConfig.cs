using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace GuidingTurtle.Configuration
{
    /// <summary>
    /// Конфигурация генератора документации
    /// </summary>
    public class DocsGenConfig
    {
        /// <summary>
        /// Настройки информации о проекте (имя, версия, ссылки).
        /// </summary>
        public ProjectConfig Project { get; set; } = new();

        /// <summary>
        /// Параметры входной документации и структуры.
        /// </summary>
        public GeneratorConfig Generator { get; set; } = new();

        /// <summary>
        /// Настройки API экстракции и анализа кода.
        /// </summary>
        public ApiConfig Api { get; set; } = new();

        /// <summary>
        /// Параметры вывода и оформления результата.
        /// </summary>
        public OutputConfig Output { get; set; } = new();

        /// <summary>
        /// Настройки кеша рендера.
        /// </summary>
        public CacheConfig Cache { get; set; } = new();

        /// <summary>
        /// Правила построения навигации.
        /// </summary>
        public NavigationConfig Navigation { get; set; } = new();

        /// <summary>
        /// Настройки перекрестных ссылок между API и гайдами.
        /// </summary>
        public LinkerConfig Linker { get; set; } = new();

        /// <summary>
        /// Загружает конфигурацию из YAML файла, либо создает дефолтную, если файл отсутствует.
        /// </summary>
        /// <param name="path">Путь к YAML-конфигурации.</param>
        /// <returns>Загруженная или стандартная конфигурация.</returns>
        public static DocsGenConfig LoadFromFile(string path)
        {
            if (!File.Exists(path)) return Default;

            var yaml = File.ReadAllText(path);
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(HyphenatedNamingConvention.Instance)
                .Build();

            return deserializer.Deserialize<DocsGenConfig>(yaml);
        }

        /// <summary>
        /// Создает стандартную конфигурацию генератора.
        /// </summary>
        /// <returns>Конфигурация с типовыми значениями.</returns>
        public static DocsGenConfig Default => new DocsGenConfig
        {
        
        };


        /// <summary>
        /// Сохраняет конфигурацию в YAML файл.
        /// </summary>
        /// <param name="path">Путь к выходному YAML.</param>
        public void SaveToFile(string path)
        {
            var serializer = new SerializerBuilder()
                .WithNamingConvention(HyphenatedNamingConvention.Instance)
                .Build();

            var yaml = serializer.Serialize(this);
            File.WriteAllText(path, yaml);
        }
    }
}