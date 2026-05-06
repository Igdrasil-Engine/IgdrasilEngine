namespace GuidingTurtle.Models
{
    /// <summary>
    /// Информация о загруженном проекте с его файлами и метаданными
    /// </summary>
    public class LoadedProject
    {
        public required ProjectType Type { get; set; }
        public required string RootPath { get; set; }
        public required string Name { get; set; }
        public string? Version { get; set; }
        public string? Description { get; set; }
        public string? Homepage { get; set; }
    
        /// <summary>
        /// Список файлов исходного кода с их абсолютными путями
        /// </summary>
        public IEnumerable<string> SourceFiles { get; set; } = [];
    
        /// <summary>
        /// Метаданные, специфичные для типа проекта
        /// </summary>
        public Dictionary<string, object> Metadata { get; set; } = new();
    }
}
