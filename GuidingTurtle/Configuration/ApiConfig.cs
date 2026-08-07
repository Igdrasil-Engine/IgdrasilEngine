namespace GuidingTurtle.Configuration
{
    /// <summary>
    /// Конфигурация для извлечения API документации из исходного кода
    /// </summary>
    public class ApiConfig
    {
        /// <summary>
        /// Использовать ли внешние инструменты для анализа кода (например, cpython для Python).
        /// </summary>
        public bool UseExternalTools { get; set; } = true;

        /// <summary>
        /// Включить ли экстракцию API из исходного кода.
        /// </summary>
        public bool EnableApiExtraction { get; set; } = true;

        /// <summary>
        /// Считать ли XML комментарии `<remarks>` при создании сводок API.
        /// </summary>
        public bool IncludeRemarks { get; set; } = true;

        /// <summary>
        /// Разрешено ли обрабатывать приватные и защищённые члены классов.
        /// </summary>
        public bool IncludeNonPublicMembers { get; set; } = false;

        /// <summary>
        /// Конфигурация для генерации документации по API.
        /// </summary>
        public ApiDocConfig DocConfig { get; set; } = new ApiDocConfig();
    }

    /// <summary>
    /// Конфигурация для генерации страниц API документации
    /// </summary>
    public class ApiDocConfig
    {
        /// <summary>
        /// Имя шаблона для страниц API
        /// </summary>
        public string Layout { get; set; } = "api";
        /// <summary>
        /// Заголовок секции API документации
        /// </summary>
        public string Title { get; set; } = "API Documentation";
        /// <summary>
        /// Описание секции API документации
        /// </summary>
        public string Description { get; set; } = string.Empty;
    }
}