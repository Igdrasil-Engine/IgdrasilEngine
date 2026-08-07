using GuidingTurtle.Services.Code.CodeExtractors;
using GuidingTurtle.Services.Code.CodeExtractors.Python;

namespace GuidingTurtle.Services.Code
{
    /// <summary>
    /// Фабрика для создания экстракторов кода с выбором стратегии извлечения
    /// </summary>
    public class CodeExtractorFactory
    {
        /// <summary>
        /// Создаёт экстрактор для указанного файла на основе расширения
        /// </summary>
        public ICodeExtractor? CreateExtractor(string filePath, string projectPath, bool useExternalTools = false)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();

            return extension switch
            {
                ".cs" => new CSharpCodeExtractor(filePath),
                ".py" => new PythonCodeExtractor(filePath, projectPath),
                // ".js" or ".ts" or ".jsx" or ".tsx" => new JavaScriptCodeExtractor(filePath),
                // ".lua" => new LuaCodeExtractor(filePath),
                _ => null
            };
        }
    }
}
