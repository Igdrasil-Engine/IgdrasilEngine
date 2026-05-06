using System.Text;
using GuidingTurtle.Configuration;
using GuidingTurtle.Models;
using IgdrasilLogging.Engine.Logging;

namespace GuidingTurtle.Services.Code
{
    /// <summary>
    /// Преобразует проект в дерево API документации
    /// Собирает код из всех файлов проекта и группирует по namespace'ам
    /// </summary>
    public class ProjectConverter
    {
        /// <summary>
        /// Фабрика для создания загрузчиков проектов в зависимости от типа
        /// </summary>
        private readonly ProjectLoaderFactory _loaderFactory = new();

        /// <summary>
        /// Сервис для преобразования исходного кода в сводки API
        /// </summary>
        private readonly CodeSummarizer _codeSummarizer;

        private readonly ILogger _logger;
        private readonly ApiConfig _apiConfig;
        private readonly ProjectConfig _projectConfig;

        /// <summary>
        /// Преобразует проект в дерево API документации
        /// Собирает код из всех файлов проекта и группирует по namespace'ам
        /// </summary>
        public ProjectConverter(ILogger logger,
            ApiConfig apiConfig,
            ProjectConfig projectConfig)
        {
            _logger = logger;
            _apiConfig = apiConfig;
            _projectConfig = projectConfig;
            _codeSummarizer = new CodeSummarizer(logger, apiConfig);
        }

        /// <summary>
        /// Загружает один или несколько проектов (из .sln или отдельный .csproj)
        /// </summary>
        public async Task<List<LoadedProject>> LoadProjectsAsync(string? configPath = null)
        {
            var projectPath = _projectConfig.Solution;

            if (!_projectConfig.IncludePrivateProjects && _projectConfig.PrivateProjects.Contains(Path.GetFileNameWithoutExtension(projectPath)))
            {
                _logger.Info($"Skipping {_projectConfig.PrivateProjects.First()} as a private project.");
                return [];
            }
            // Если путь относительный, разрешаем его относительно пути конфига
            if (!string.IsNullOrEmpty(projectPath) && !Path.IsPathRooted(projectPath) && !string.IsNullOrEmpty(configPath))
            {
                projectPath = Path.Combine(configPath, projectPath);
            }

            if (string.IsNullOrWhiteSpace(projectPath))
                return [];

            var projects =  await _loaderFactory.LoadProjectsAsync(
                projectPath,
                _projectConfig.Name,
                _projectConfig.Version,
                _projectConfig.Description,
                _projectConfig.Homepage
            );
            if (_projectConfig.IncludePrivateProjects) return projects;
            return [.. projects
                .Where(p => !_projectConfig.PrivateProjects.Contains(p.Name))];
        }

        /// <summary>
        /// Загружает проект и определяет его тип автоматически
        /// </summary>
        public async Task<LoadedProject?> LoadProjectAsync(string? configPath = null)
        {
            var projects = await LoadProjectsAsync(configPath);
            return projects.FirstOrDefault();
        }

        /// <summary>
        /// Определяет тип проекта по его пути
        /// </summary>
        public ProjectType DetectProjectType()
        {
            return _loaderFactory.DetectProjectType(_projectConfig.Solution);
        }

        /// <summary>
        /// Загружает проект и собирает готовое дерево API на основе namespace'ов с документацией
        /// </summary>
        public ContentTree ConvertToApiTreeAsync(LoadedProject loadedProject)
        {
            var pages = new Dictionary<string, ContentTree>();

            foreach (var sourceFile in loadedProject.SourceFiles)
            {
                var extractor = CreateExtractorForFile(sourceFile, loadedProject.RootPath);
                if (extractor == null)
                    continue;
                var namespaces = _codeSummarizer.SummarizeByNamespace(extractor);
                foreach (var (ns, tree) in namespaces)
                    if (!pages.TryAdd(ns, tree))
                        AddRecursively(pages[ns], string.Empty, tree);
            }

            return BuildContentTree(pages, $"API: {loadedProject.Name} v{loadedProject.Version}");
        }

        private ContentTree BuildContentTree(Dictionary<string, ContentTree> pages, string name = "API")
        {
            var classes = pages.Values
                .SelectMany(t => t.Children.Values).ToHashSet();
            var root = new ContentTree();
            foreach (var (ns, tree) in pages)
                AddRecursively(root, ns, tree);
            CreateNamespacePages(root, classes, name);
            return root;
        }

        private void CreateNamespacePages(ContentTree tree, HashSet<ContentTree> classes, string name = "API")
        {
            var sb = new StringBuilder();
            foreach (var path in tree.Paths)
            {
                var indexPath = Path.Combine(
                    Path.GetDirectoryName(path) ?? path, 
                    "index.md"
                );
                if (File.Exists(indexPath))
                    sb.AppendLine(File.ReadAllText(indexPath));
            }
        
            var namespaces = tree.Children
                .Where(c => !classes.Contains(c.Value)).ToList();
            if (namespaces.Count > 0)
            {
                sb.AppendLine("## Namespaces:");
                foreach (var (childName, childTree) in namespaces)
                {
                    sb.AppendLine($"#### [{childName}](./{childName.ToLower()}/)");
                    CreateNamespacePages(childTree, classes, childName);
                }
                sb.AppendLine();
            }
            if (tree.Content != null)
            {
                sb.AppendLine("---");
                sb.AppendLine("## Content:");
                sb.AppendLine(tree.Content);
            }
            tree.Content = PageTemplatePresets.GenerateApiPage(
                _apiConfig.DocConfig, 
                tree.Name ?? name,
                sb.ToString()
            );
        }

        /// <summary>
        /// Рекурсивно добавляет дочернее дерево в родительское по указанному пути
        /// </summary>
        /// <param name="parent">Родительское дерево содержимого</param>
        /// <param name="path">Путь для добавления дочернего дерева</param>
        /// <param name="child">Дочернее дерево содержимого</param>
        private static void AddRecursively(ContentTree parent, string path, ContentTree child)
        {
            while (true)
            {
                if (string.IsNullOrEmpty(path))
                {
                    // Добавляем в текущий узел
                    parent.Content += "\n" + child.Content;
                    foreach (var (childName, childTree) in child.Children)
                        parent.Children[childName] = childTree;
                    return;
                }

                var index = path.IndexOf('.');
                if (index == -1)
                {
                    // Последний уровень
                    if (parent.Children.TryGetValue(path, out var value))
                        AddRecursively(value, string.Empty, child);
                    else
                    {
                        child.Name = path;
                        parent.Children[path] = child;
                    }

                    return;
                }

                var nextPart = path[..index];
                var remainingPath = path[(index + 1)..];
                if (!parent.Children.ContainsKey(nextPart))
                    parent.Children[nextPart] = new ContentTree();
                parent = parent.Children[nextPart];
                path = remainingPath;
            }
        }


        /// <summary>
        /// Создаёт подходящий экстрактор для файла на основе расширения
        /// </summary>
        private ICodeExtractor? CreateExtractorForFile(string? filePath, string projectPath)
        {
            if (string.IsNullOrEmpty(filePath))
                return null;

            var factory = new CodeExtractorFactory();
            try {
                return factory.CreateExtractor(filePath, projectPath, _apiConfig.UseExternalTools);
            } catch (Exception e)
            {
                _logger.Warning($"Code extractor creation failed for file '{filePath}': {e}");
                return null;
            }
        }
    }
}
