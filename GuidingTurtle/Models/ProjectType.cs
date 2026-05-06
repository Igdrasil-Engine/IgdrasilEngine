namespace GuidingTurtle.Models
{
    /// <summary>
    /// Тип проекта, определяется по структуре файлов
    /// </summary>
    public enum ProjectType
    {
        /// <summary>
        /// .NET проект (наличие Solution или csproj файла)
        /// </summary>
        DotNet,

        /// <summary>
        /// Обычная директория с файлами (Python, Lua, JavaScript и любые другие)
        /// </summary>
        Directory,

        /// <summary>
        /// Неизвестный тип проекта
        /// </summary>
        Unknown
    }
}
