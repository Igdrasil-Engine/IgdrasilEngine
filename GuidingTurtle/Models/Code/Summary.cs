namespace GuidingTurtle.Models.Code
{
    /// <summary>
    /// Представляет XML-документацию элемента кода
    /// </summary>
    public class CodeDocumentation
    {
        /// <summary>
        /// Описание элемента
        /// </summary>
        public required string? Summary { get; set; }
        /// <summary>
        /// Описания параметров метода
        /// </summary>
        public IReadOnlyDictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();
        /// <summary>
        /// Описания параметров типа метода
        /// </summary>
        public IReadOnlyDictionary<string, string> TypeParameters { get; set; } = new Dictionary<string, string>();
        /// <summary>
        /// Описание возвращаемого значения
        /// </summary>
        public string? Returns { get; set; }

        /// <summary>
        /// Дополнительные замечания
        /// </summary>
        public string? Remarks { get; set; }
        /// <summary>
        /// Пример использования
        /// </summary>
        public string? Example { get; set; }

    }
}