namespace GuidingTurtle.Models.Code
{
    /// <summary>
    /// Представляет местоположение элемента кода в исходном файле
    /// </summary>
    public class CodeLocation
    {
        /// <summary>
        /// Путь к файлу с исходным кодом
        /// </summary>
        public required string FilePath { get; set; }
        /// <summary>
        /// Номер начальной строки
        /// </summary>
        public required int StartLine { get; set; }
        /// <summary>
        /// Номер конечной строки
        /// </summary>
        public required int EndLine { get; set; }
        /// <summary>
        /// Номер начальной колонки
        /// </summary>
        public int StartColumn { get; set; }
        /// <summary>
        /// Номер конечной колонки
        /// </summary>
        public int EndColumn { get; set; }
    }
}
