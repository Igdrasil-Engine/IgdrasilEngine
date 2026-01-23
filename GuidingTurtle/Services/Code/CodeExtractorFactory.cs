using GuidingTurtle.Services.Code.CodeExtractors;
using JavaCodeExtractor = GuidingTurtle.Services.Code.CodeExtractors.JavaCodeExtractor;
using RustCodeExtractor = GuidingTurtle.Services.Code.CodeExtractors.RustCodeExtractor;

namespace GuidingTurtle.Services.Code;

/// <summary>
/// Фабрика для создания экстракторов кода с выбором стратегии извлечения
/// </summary>
public class CodeExtractorFactory
{
    /// <summary>
    /// Создаёт экстрактор для указанного файла на основе расширения
    /// </summary>
    public ICodeExtractor? CreateExtractor(string filePath, bool useExternalTools = false)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        return extension switch
        {
            ".cs" => new CsharpCodeExtractor(filePath),
            ".java" => new JavaCodeExtractor(filePath),
            ".py" => new PythonCodeExtractor(filePath),
            ".js" or ".ts" or ".jsx" or ".tsx" => new JavaScriptCodeExtractor(filePath),
            ".rs" => new RustCodeExtractor(filePath),
            ".lua" => new LuaCodeExtractor(filePath),
            _ => null
        };
    }

    /// <summary>
    /// Создаёт экстрактор для кода из строки с указанием языка
    /// </summary>
    public ICodeExtractor? CreateExtractorFromSource(string sourceCode, string language, string fileName, bool useExternalTools = false)
    {
        return language.ToLowerInvariant() switch
        {
            "csharp" or "cs" or "c#" => new CsharpCodeExtractor(sourceCode, fileName),
            "java" => new JavaCodeExtractor(sourceCode, fileName),
            "python" or "py" => new PythonCodeExtractor(sourceCode, fileName),
            "javascript" or "js" or "typescript" or "ts" => new JavaScriptCodeExtractor(sourceCode, fileName),
            "rust" or "rs" => new RustCodeExtractor(sourceCode, fileName),
            "lua" => new LuaCodeExtractor(sourceCode, fileName),
            _ => null
        };
    }
}
