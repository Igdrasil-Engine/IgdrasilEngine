using GuidingTurtle.Models;

namespace GuidingTurtle.Services.Code.ProjectLoaders;

/// <summary>
/// Лоадер для Lua проектов
/// Ищет .lua файлы от корня
/// </summary>
public class LuaProjectLoader : IProjectLoader
{
    public ProjectType ProjectType => ProjectType.Lua;

    public bool CanLoad(string path)
    {
        var dirPath = Directory.Exists(path) ? path : Path.GetDirectoryName(path);
        if (string.IsNullOrEmpty(dirPath)) return false;

        return Directory.GetFiles(dirPath, "*.lua", SearchOption.AllDirectories).Any();
    }

    public async Task<LoadedProject> LoadAsync(string path, string projectName, string? version = null, string? description = null, string? homepage = null)
    {
        var rootPath = Path.IsPathRooted(path) ? path : Path.GetFullPath(path);
        
        if (!Directory.Exists(rootPath))
            rootPath = Path.GetDirectoryName(rootPath) ?? rootPath;

        var sourceFiles = new List<string>();
        
        // Ищем все .lua файлы
        sourceFiles.AddRange(Directory.GetFiles(rootPath, "*.lua", SearchOption.AllDirectories));

        return new LoadedProject
        {
            Type = ProjectType.Lua,
            RootPath = rootPath,
            Name = projectName,
            Version = version,
            Description = description,
            Homepage = homepage,
            SourceFiles = sourceFiles
        };
    }
}
