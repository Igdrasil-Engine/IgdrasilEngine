using System.Collections;
using IgdrasilLogging.Engine.Logging;

namespace SapphireCodegen.Utils
{
    /// <summary>
    /// Утилита для работы с файлами проектов .csproj
    /// Извлекает зависимости и параметры модулей из проектов
    /// </summary>
    public class ProjectHelper
    {
        /// <summary>
        /// Извлекает список путей к зависимым проектам из файла .csproj
        /// </summary>
        /// <param name="filePath">Путь к файлу .csproj</param>
        /// <returns>Список полных путей к зависимым проектам</returns>
        public static List<string> GetProjectDependencies(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            return (from line in lines
                    select line.Trim()
                    into trimmedLine
                    where trimmedLine.StartsWith("<ProjectReference Include=")
                    let startIndex = trimmedLine.IndexOf('"') + 1
                    let endIndex = trimmedLine.IndexOf('"', startIndex)
                    select trimmedLine.Substring(startIndex, endIndex - startIndex)
                    into relativePath
                    select Path.GetFullPath(Path.Combine(Path.GetDirectoryName(filePath) ?? string.Empty, relativePath)))
                .ToList();
        }

        /// <summary>
        /// Рекурсивно разрешает параметры модуля из проекта и его зависимостей
        /// Читает module_params.yml файлы и объединяет параметры от зависимостей
        /// </summary>
        /// <param name="filePath">Путь к файлу .csproj</param>
        /// <param name="logger">Логгер для записи ошибок</param>
        /// <returns>Словарь параметров модуля, собранных из проекта и всех зависимостей</returns>
        public static Dictionary<string, object> ResolveModuleParameters(string filePath, ILogger logger)
        {
            try
            {
                var allParams = new Dictionary<string, object>();
                var projectDependencies = GetProjectDependencies(filePath);
                foreach (var dependencyParams in projectDependencies
                             .Select(d => ResolveModuleParameters(d, logger)))
                    Merger.MergeDictionary(dependencyParams, allParams);
                var path = Path.GetDirectoryName(filePath) ?? string.Empty;
                var pathConfigFile = Path.Combine(path, "module_params.yml");
                if (File.Exists(pathConfigFile))
                    Merger.MergeDictionary(YamlConfig.LoadFromFile(pathConfigFile), allParams);
                return allParams;
            }
            catch (Exception ex)
            {
                logger.Error($"Failed to resolve module parameters from project file {filePath}: {ex.Message}");
                return new Dictionary<string, object>();
            }
        }
    }
}