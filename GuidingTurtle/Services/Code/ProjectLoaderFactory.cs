using GuidingTurtle.Models;
using GuidingTurtle.Services.Code.ProjectLoaders;

namespace GuidingTurtle.Services.Code
{
    /// <summary>
    /// Фабрика для выбора подходящего лоадера проекта по его структуре
    /// </summary>
    public class ProjectLoaderFactory
    {
        private readonly IProjectLoader[] _loaders;

        public ProjectLoaderFactory()
        {
            _loaders = [
                new DotNetProjectLoader(),
                new DirectoryProjectLoader()
                // DotNetProjectLoader должен быть первым, чтобы .sln/.csproj обрабатывались как .NET проекты
            ];
        }

        /// <summary>
        /// Определяет тип проекта по пути
        /// </summary>
        public ProjectType DetectProjectType(string path)
        {
            if (!Directory.Exists(path) && !File.Exists(path))
                return ProjectType.Unknown;

            var loader = _loaders.FirstOrDefault(l => l.CanLoad(path));
            return loader?.ProjectType ?? ProjectType.Unknown;
        }

        /// <summary>
        /// Получает лоадер для указанного типа проекта
        /// </summary>
        public IProjectLoader? GetLoader(ProjectType projectType)
        {
            return _loaders.FirstOrDefault(l => l.ProjectType == projectType);
        }

        /// <summary>
        /// Получает лоадер на основе пути к проекту
        /// </summary>
        public IProjectLoader? GetLoaderForPath(string path)
        {
            return _loaders.FirstOrDefault(l => l.CanLoad(path));
        }

        /// <summary>
        /// Загружает проект автоматически определяя его тип
        /// </summary>
        public async Task<LoadedProject?> LoadProjectAsync(string path, string projectName, string? version = null, string? description = null, string? homepage = null)
        {
            var loader = GetLoaderForPath(path);
            if (loader == null)
                return null;

            return await loader.LoadAsync(path, projectName, version, description, homepage);
        }

        /// <summary>
        /// Загружает множество проектов (используется для .sln и других составных структур)
        /// </summary>
        public async Task<List<LoadedProject>> LoadProjectsAsync(string path, string projectName, string? version = null, string? description = null, string? homepage = null)
        {
            var loader = GetLoaderForPath(path);
            if (loader == null) return [];

            return await loader.LoadMultipleAsync(path, projectName, version, description, homepage);
        }
    }
}
