using IgdrasilLogging.Engine.Logging;
using SapphireCodegen.Utils;

namespace SapphireCodegen.Codegen;

/// <summary>
/// Генератор кода для папки с шаблонами
/// Рекурсивно обрабатывает все файлы .scriban/.sbn и вложенные папки
/// </summary>
/// <param name="path">Полный путь к папке для обработки</param>
/// <param name="moduleParameters">Параметры уровня модуля (из .csproj)</param>
/// <param name="pathParameters">Параметры из родительских params.yml</param>
/// <param name="codegenLogger">Логгер для событий генерации кода</param>
/// <param name="ioLogger">Логгер для операций ввода-вывода</param>
public class CodegenFolder(
    string path,
    Dictionary<string, object> moduleParameters,
    Dictionary<string, object> pathParameters,
    ILogger codegenLogger,
    ILogger ioLogger
) : ICodegen {
    /// <summary>
    /// Генерирует код для всех шаблонов в папке и рекурсивно обрабатывает подпапки
    /// Загружает локальные параметры из params.yml если они существуют
    /// </summary>
    /// <returns>Task представляющий асинхронную операцию генерации</returns>
    public async Task GenerateCode()
    {
        try
        {
            if (File.Exists(Path.Combine(path, ".sapphireignore")))
            {
                codegenLogger.Info($"Skipping code generation in folder {path} due to presence of .sapphireignore file.");
                return;
            }
            var pathConfigFile = Path.Combine(path, "params.yml");
            var pathParams = pathParameters;
            if (File.Exists(pathConfigFile))
            {
                ioLogger.Debug($"Found folder parameters file at {pathConfigFile}, loading parameters.");
                var folderParams = YamlConfig.LoadFromFile(pathConfigFile);
                pathParams = new Dictionary<string, object>(pathParams);
                Merger.MergeDictionary(folderParams, pathParams);
            }

            var moduleParams = moduleParameters;
            var projectFiles = Directory.GetFiles(path, "*.csproj", SearchOption.TopDirectoryOnly);
            if (projectFiles.Length > 0)
            {
                codegenLogger.Debug($"Generating code in folder: {path}");
                var csprojFile = projectFiles[0];
                ioLogger.Info($"Found project file at {csprojFile}, loading parameters.");
                moduleParams = ProjectHelper.ResolveModuleParameters(csprojFile, ioLogger);
            }


            List<Task> tasks = [];
            var directoryInfo = new DirectoryInfo(path);
            // Process codegen files
            var codegenFiles = directoryInfo.GetFiles("*.*", SearchOption.TopDirectoryOnly)
                .Where(f => f.Extension.StartsWith(".scriban") || f.Extension.StartsWith(".sbn"));
            tasks.AddRange(codegenFiles.Select(fileInfo =>
                    new CodegenFile(fileInfo.FullName, moduleParams, pathParams, codegenLogger,  ioLogger))
                .Select(codegenFile => codegenFile.GenerateCode()));

            // Process subdirectories
            var directories = directoryInfo.GetDirectories("*", SearchOption.TopDirectoryOnly);
            tasks.AddRange(directories.Select(dirInfo =>
                    new CodegenFolder(dirInfo.FullName, moduleParams, pathParams, codegenLogger, ioLogger))
                .Select(codegenFolder => codegenFolder.GenerateCode()));

            await Task.WhenAll(tasks);
        }
        catch (Exception ex)
        {
            codegenLogger.Error($"Error during code generation in folder {path}: {ex}");
            throw;
        }
    }
}
