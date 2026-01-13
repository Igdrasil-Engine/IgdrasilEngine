using IgdrasilLogging.Engine.Logging;
using SapphireCodegen.Utils;

namespace SapphireCodegen.Codegen;

public class CodegenFolder(
    string path,
    Dictionary<string, object> moduleParameters,
    Dictionary<string, object> pathParameters,
    ILogger codegenLogger,
    ILogger ioLogger
) : ICodegen {
    public async Task GenerateCode()
    {
        try
        {
            var pathConfigFile = Path.Combine(path, "params.yml");
            var pathParams = pathParameters;
            if (File.Exists(pathConfigFile))
            {
                ioLogger.Debug($"Found folder parameters file at {pathConfigFile}, loading parameters.");
                var folderParams = YamlConfig.LoadFromFile(pathConfigFile);
                pathParams = new Dictionary<string, object>(pathParams);
                foreach (var (key, value) in folderParams)
                    pathParams[key] = value;
            }

            var moduleParams = moduleParameters;
            var projectFiles = Directory.GetFiles(path, "*.csproj", SearchOption.TopDirectoryOnly);
            if (projectFiles.Length > 0)
            {
                
                codegenLogger.Debug($"Generating code in folder: {path}");
                moduleParams = new Dictionary<string, object>(moduleParams);
                var csprojFile = projectFiles[0];
                ioLogger.Debug($"Found project file at {csprojFile}, loading parameters.");

                var projectDependencies = ProjectHelper.GetProjectDependencies(csprojFile);
                ioLogger.Debug($"Found {projectDependencies.Count} project dependencies:\n- {string.Join("\n- ", projectDependencies)}");
                // Resolve parameters from dependencies
                foreach (var dependencyParams in projectDependencies.Select(ProjectHelper.ResolveModuleParameters))
                foreach (var (key, value) in dependencyParams)
                    moduleParams[key] = value;
                // Resolve parameters from the project itself
                var projectModuleParams = ProjectHelper.ResolveModuleParameters(csprojFile);
                foreach (var (key, value) in projectModuleParams)
                    moduleParams[key] = value;
            }


            List<Task> tasks = [];
            var directoryInfo = new DirectoryInfo(path);
            // Process codegen files
            var codegenFiles = directoryInfo.GetFiles("*.*", SearchOption.TopDirectoryOnly)
                .Where(f => f.Extension.StartsWith(".scriban") || f.Extension.StartsWith(".sbn") || f.Extension.StartsWith(".liquid"));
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
