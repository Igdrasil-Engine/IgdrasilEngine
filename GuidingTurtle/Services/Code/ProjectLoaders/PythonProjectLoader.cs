using GuidingTurtle.Models;

namespace GuidingTurtle.Services.Code.ProjectLoaders;

/// <summary>
/// Лоадер для Python проектов
/// Ищет .py файлы от корня, поддерживает setup.py и pyproject.toml
/// </summary>
public class PythonProjectLoader : IProjectLoader
{
    public ProjectType ProjectType => ProjectType.Python;

    public bool CanLoad(string path)
    {
        var dirPath = Directory.Exists(path) ? path : Path.GetDirectoryName(path);
        if (string.IsNullOrEmpty(dirPath)) return false;

        var hasPyFiles = Directory.GetFiles(dirPath, "*.py", SearchOption.AllDirectories).Any();
        var hasPyProject = File.Exists(Path.Combine(dirPath, "pyproject.toml")) ||
                          File.Exists(Path.Combine(dirPath, "setup.py"));

        return hasPyFiles || hasPyProject;
    }

    public async Task<LoadedProject> LoadAsync(string path, string projectName, string? version = null, string? description = null, string? homepage = null)
    {
        var rootPath = Path.IsPathRooted(path) ? path : Path.GetFullPath(path);
        
        if (!Directory.Exists(rootPath))
            rootPath = Path.GetDirectoryName(rootPath) ?? rootPath;

        var sourceFiles = new List<string>();
        
        // Ищем все .py файлы
        sourceFiles.AddRange(Directory.GetFiles(rootPath, "*.py", SearchOption.AllDirectories)
            .Where(f => !f.Contains(Path.Combine("venv", "")) && 
                       !f.Contains(Path.Combine(".venv", "")) &&
                       !f.Contains(Path.Combine("__pycache__", ""))));

        var metadata = new Dictionary<string, object>();
        
        // Пытаемся загрузить метаданные из pyproject.toml
        var pyProjectPath = Path.Combine(rootPath, "pyproject.toml");
        if (File.Exists(pyProjectPath))
            metadata["pyproject_path"] = pyProjectPath;

        return new LoadedProject
        {
            Type = ProjectType.Python,
            RootPath = rootPath,
            Name = projectName,
            Version = version,
            Description = description,
            Homepage = homepage,
            SourceFiles = sourceFiles,
            Metadata = metadata
        };
    }
}
