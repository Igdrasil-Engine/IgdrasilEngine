using GuidingTurtle.Models;

namespace GuidingTurtle.Services.Code.ProjectLoaders
{
    /// <summary>
    /// Лоадер для обычных директорий с файлами (Python, Lua, JavaScript, и любые другие).
    /// Рекурсивно собирает все файлы из директории.
    /// </summary>
    public class DirectoryProjectLoader : IProjectLoader
    {
        public ProjectType ProjectType => ProjectType.Directory;

        public bool CanLoad(string path)
        {
            // Проверяем, что это директория (а не .sln/.csproj файл)
            return Directory.Exists(path);
        }

        public Task<LoadedProject> LoadAsync(string path, string projectName, string? version = null, string? description = null, string? homepage = null)
        {
            var absolutePath = Path.IsPathRooted(path) ? path : Path.GetFullPath(path);
        
            if (!Directory.Exists(absolutePath))
                throw new DirectoryNotFoundException($"Directory not found: {path}");

            var sourceFiles = new List<string>();

            // Рекурсивно собираем все файлы из директории
            CollectFiles(absolutePath, sourceFiles);

            var project = new LoadedProject
            {
                Type = ProjectType.Directory,
                RootPath = absolutePath,
                Name = projectName,
                Version = version,
                Description = description,
                Homepage = homepage,
                SourceFiles = sourceFiles
            };

            return Task.FromResult(project);
        }

        public async Task<List<LoadedProject>> LoadMultipleAsync(string path, string projectName, string? version = null, string? description = null, string? homepage = null)
        {
            var project = await LoadAsync(path, projectName, version, description, homepage);
            return [project];
        }

        /// <summary>
        /// Рекурсивно собирает все файлы из директории
        /// </summary>
        private void CollectFiles(string directory, List<string> files)
        {
            try
            {
                // Добавляем все файлы из текущей директории
                files.AddRange(Directory.GetFiles(directory));

                // Рекурсивно обходим поддиректории
                foreach (var subDir in Directory.GetDirectories(directory))
                {
                    CollectFiles(subDir, files);
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Пропускаем директории без доступа
            }
            catch (DirectoryNotFoundException)
            {
                // Пропускаем несуществующие директории
            }
        }
    }
}
