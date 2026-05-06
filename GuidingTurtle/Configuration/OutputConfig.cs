namespace GuidingTurtle.Configuration
{
    /// <summary>
    /// Конфигурация выходной директории для сгенерированных файлов
    /// </summary>
    public class OutputConfig
    {
        /// <summary>
        /// Путь к директории, где будут сохранены сгенерированные HTML файлы.
        /// </summary>
        public string OutputPath { get; set; } = "./docs";
    
    }
}