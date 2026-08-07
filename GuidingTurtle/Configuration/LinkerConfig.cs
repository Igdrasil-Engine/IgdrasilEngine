namespace GuidingTurtle.Configuration
{
    /// <summary>
    /// Конфигурация перекрестных ссылок между API и Markdown документацией
    /// </summary>
    public class LinkerConfig
    {
        /// <summary>
        /// Путь к API документации в сгенерированных HTML файлах.
        /// </summary>
        public string ApiPath { get; set; } = "api";

        /// <summary>
        /// Путь к markdown документации в сгенерированных HTML файлах.
        /// </summary>
        public string DocsPath { get; set; } = "docs";


        /// <summary>
        /// Включать ли ссылки на API документацию из markdown документации.
        /// </summary>
        public bool EnableMarkdownApiLinks { get; set; } = true;

        /// <summary>
        /// Включать ли ссылки на markdown документацию из API документации.
        /// </summary>
        public bool EnableApiMarkdownLinks { get; set; } = true;

        /// <summary>
        /// Специальный маркер ссылок на markdown-документы в <see> (например, ".doc").
        /// </summary>
        public string DocReferenceMarker { get; set; } = ".doc";

    }
}