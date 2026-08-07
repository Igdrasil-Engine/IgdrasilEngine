using System.Xml.Linq;
using GuidingTurtle.Models;

namespace GuidingTurtle.Services.Code.ProjectLoaders
{
    /// <summary>
    /// Лоадер для .NET проектов (C#)
    /// Поддерживает как Solution (.sln), так и Project файлы (.csproj)
    /// Для .sln - загружает каждый .csproj как отдельный проект
    /// Для .csproj - загружает один проект
    /// </summary>
    public class DotNetProjectLoader : IProjectLoader
    {
        public ProjectType ProjectType => ProjectType.DotNet;

        public bool CanLoad(string path)
        {
            var fileName = Path.GetFileName(path);
            return path.EndsWith(".sln") || path.EndsWith(".csproj");
        }

        public async Task<LoadedProject> LoadAsync(string path, string projectName, string? version = null, string? description = null, string? homepage = null)
        {
            var absolutePath = Path.IsPathRooted(path) ? path : Path.GetFullPath(path);
        
            if (absolutePath.EndsWith(".sln"))
            {
                // Для .sln возвращаем первый проект (или можно выбросить исключение)
                var projects = await LoadMultipleAsync(absolutePath, projectName, version, description, homepage);
                return projects.FirstOrDefault() ?? throw new InvalidOperationException($"No projects found in solution: {path}");
            }
            else if (absolutePath.EndsWith(".csproj"))
            {
                return LoadFromProject(absolutePath, projectName, version, description, homepage);
            }

            throw new InvalidOperationException($"Unsupported project file: {path}");
        }

        /// <summary>
        /// Загружает все .csproj файлы из .sln как отдельные проекты
        /// </summary>
        public async Task<List<LoadedProject>> LoadMultipleAsync(string path, string projectName, string? version = null, string? description = null, string? homepage = null)
        {
            var absolutePath = Path.IsPathRooted(path) ? path : Path.GetFullPath(path);
            var projects = new List<LoadedProject>();

            if (absolutePath.EndsWith(".sln"))
            {
                projects.AddRange(LoadProjectsFromSolution(absolutePath, version, description, homepage));
            }
            else if (absolutePath.EndsWith(".csproj"))
            {
                projects.Add(LoadFromProject(absolutePath, projectName, version, description, homepage));
            }

            return projects;
        }

        /// <summary>
        /// Загружает каждый .csproj из .sln как отдельный проект
        /// </summary>
        private List<LoadedProject> LoadProjectsFromSolution(string slnPath, string? version, string? description, string? homepage)
        {
            var projects = new List<LoadedProject>();
            var slnDir = Path.GetDirectoryName(slnPath) ?? slnPath;

            // Парсим .sln файл для поиска .csproj файлов
            var csprojPaths = ExtractProjectPathsFromSolution(slnPath);

            foreach (var csprojPath in csprojPaths)
            {
                var fullCsprojPath = Path.Combine(slnDir, csprojPath);
                if (!File.Exists(fullCsprojPath))
                    continue;

                var projectName = Path.GetFileNameWithoutExtension(fullCsprojPath);
                var project = LoadFromProject(fullCsprojPath, projectName, version, description, homepage);
                projects.Add(project);
            }

            return projects;
        }

        /// <summary>
        /// Загружает один .csproj файл с его исходными файлами
        /// </summary>
        private LoadedProject LoadFromProject(string csprojPath, string projectName, string? version, string? description, string? homepage)
        {
            var projectDir = Path.GetDirectoryName(csprojPath) ?? csprojPath;
            var sourceFiles = new List<string>();

            // Ищем все .cs файлы только в директории этого проекта (исключая bin и obj)
            sourceFiles.AddRange(Directory.GetFiles(projectDir, "*", SearchOption.AllDirectories)
                .Where(f => !f.Contains(Path.Combine("bin", "")) && !f.Contains(Path.Combine("obj", ""))));

            // Load project metadata from .csproj
            var projectXml = XDocument.Load(csprojPath);
            var group = projectXml.Root?.Element("PropertyGroup");
        
            return new LoadedProject
            {
                Type = ProjectType.DotNet,
                RootPath = projectDir,
                Name = group?.Element("Title")?.Value ?? projectName,
                Version = group?.Element("Version")?.Value ?? version,
                Description = group?.Element("Description")?.Value ?? description,
                Homepage = group?.Element("Homepage")?.Value ?? homepage,
                SourceFiles = sourceFiles
            };
        }

        /// <summary>
        /// Извлекает пути к .csproj файлам из .sln файла
        /// </summary>
        private List<string> ExtractProjectPathsFromSolution(string slnPath)
        {
            var projects = new List<string>();
        
            try
            {
                var lines = File.ReadAllLines(slnPath);
            
                foreach (var line in lines)
                {
                    // Ищем строки вида: Project("{...}") = "...", "path/to/project.csproj", "..."
                    if (line.StartsWith("Project(") && line.Contains(".csproj"))
                    {
                        // Парсим относительный путь к .csproj
                        var match = System.Text.RegularExpressions.Regex.Match(line, @", ""([^""]+\.csproj)""");
                        if (match.Success)
                        {
                            var csprojPath = match.Groups[1].Value;
                            projects.Add(csprojPath);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to parse solution file: {slnPath}", ex);
            }

            return projects;
        }
    }
}
