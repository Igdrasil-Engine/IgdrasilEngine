namespace GuidingTurtle.Configuration
{
    /// <summary>
    /// Конфигурация генератора HTML и обработки контента
    /// </summary>
    public class GeneratorConfig
    {
        /// <summary>
        /// Путь к директории с шаблонами Scriban.
        /// </summary>
        public string TemplatePath { get; set; } = "./Templates";

        /// <summary>
        /// Имя шаблона по умолчанию для обычных страниц.
        /// </summary>
        public string DefaultTemplateName { get; set; } = "page";

        /// <summary>
        /// Имя шаблона, используемого для отображения ошибок рендера.
        /// </summary>
        public string ErrorTemplateName { get; set; } = "error";
    
        /// <summary>
        /// Имя шаблона для страниц проектов.
        /// </summary>
        public string ProjectTemplateName { get; set; } = "project";
    
        /// <summary>
        /// Имя шаблона для домашней страницы.
        /// </summary>
        public string HomeTemplateName { get; set; } = "home";

        /// <summary>
        /// Путь к директории с Markdown файлами для генерации контента.
        /// </summary>
        public string ContentPath { get; set; } = "./Docs";

        /// <summary>
        /// Включать ли приватные markdown документы в генерацию документации.
        /// </summary>
        public bool IncludePrivateDocs { get; set; } = false;

        /// <summary>
        /// Включить режим отладки генератора.
        /// </summary>
        public bool Debug { get; set; } = false;

        /// <summary>
        /// Название корневой страницы директории.
        /// </summary>
        public string[] IndexPageNames { get; set; } = ["index.md"];
    }
}