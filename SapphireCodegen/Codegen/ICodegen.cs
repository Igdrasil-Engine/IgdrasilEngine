namespace SapphireCodegen.Codegen
{
    /// <summary>
    /// Базовый интерфейс для всех компонентов генерации кода
    /// Реализуется как файлами шаблонов, так и папками с шаблонами
    /// </summary>
    public interface ICodegen
    {
        /// <summary>
        /// Асинхронно генерирует код на основе шаблонов
        /// </summary>
        /// <returns>Task представляющий асинхронную операцию генерации</returns>
        public Task GenerateCode();
    }
}