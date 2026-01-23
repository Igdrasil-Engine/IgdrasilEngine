namespace GuidingTurtle.Models;

/// <summary>
/// Тип проекта, определяется по структуре и расширениям файлов
/// </summary>
public enum ProjectType
{
    /// <summary>
    /// .NET проект (Solution или csproj файл)
    /// </summary>
    DotNet,

    /// <summary>
    /// Python проект (наличие .py файлов и setup.py / pyproject.toml)
    /// </summary>
    Python,

    /// <summary>
    /// Lua проект (наличие .lua файлов)
    /// </summary>
    Lua,

    /// <summary>
    /// JavaScript/TypeScript проект (наличие package.json или .js/.ts файлов)
    /// </summary>
    JavaScript,

    /// <summary>
    /// Java проект (наличие .java файлов и pom.xml / build.gradle)
    /// </summary>
    Java,

    /// <summary>
    /// Rust проект (наличие Cargo.toml)
    /// </summary>
    Rust,

    /// <summary>
    /// Неизвестный тип проекта
    /// </summary>
    Unknown
}
