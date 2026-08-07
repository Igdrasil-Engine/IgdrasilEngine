namespace GuidingTurtle.Configuration
{
    /// <summary>
    /// Конфигурация проекта: метаданные, пути и настройки включения
    /// </summary>
    public class ProjectConfig
    {
        /// <summary>
        /// Путь к решению или проекту для сканирования.
        /// </summary>
        public string Solution { get; set; } = string.Empty;

        /// <summary>
        /// Человекочитаемое имя проекта.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Версия проекта для отображения в документации.
        /// </summary>
        public string Version { get; set; } = "1.0.0";

        /// <summary>
        /// Описание проекта (опционально).
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Ссылка на сайт или репозиторий проекта.
        /// </summary>
        public string? Homepage { get; set; }
    
        /// <summary>
        /// Список приватных проектов, документация которых генерируется при включенном флаге для приватных проектов.
        /// </summary>
        public string[] PrivateProjects { get; set; } = [];
    
        /// <summary>
        /// Флаг, указывающий, следует ли включать приватные проекты в генерацию документации.
        /// </summary>
        public bool IncludePrivateProjects { get; set; } = false;
    }
}