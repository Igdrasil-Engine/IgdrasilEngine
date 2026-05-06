using GuidingTurtle.Models;

namespace GuidingTurtle.Services.Code
{
    /// <summary>
    /// Интерфейс для загрузки проектов разных типов
    /// </summary>
    public interface IProjectLoader
    {
        ProjectType ProjectType { get; }
        /// <summary>
        /// Проверяет, может ли этот лоадер обработать проект по пути
        /// </summary>
        bool CanLoad(string path);

        /// <summary>
        /// Загружает проект и возвращает информацию о нём
        /// </summary>
        Task<LoadedProject> LoadAsync(string path, string projectName, string? version = null, string? description = null, string? homepage = null);

        /// <summary>
        /// Загружает множество проектов (используется для .sln и других составных структур)
        /// По умолчанию возвращает один проект из LoadAsync
        /// </summary>
        async Task<List<LoadedProject>> LoadMultipleAsync(string path, string projectName, string? version = null, string? description = null, string? homepage = null)
        {
            var project = await LoadAsync(path, projectName, version, description, homepage);
            return new List<LoadedProject> { project };
        }
    }
}
