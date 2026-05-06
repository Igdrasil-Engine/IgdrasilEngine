using System.Text;
using System.Text.RegularExpressions;
using GuidingTurtle.Configuration;
using GuidingTurtle.Models;
using GuidingTurtle.Utils;

namespace GuidingTurtle.Services
{
    /// <summary>
    /// Статические пресеты/шаблоны страниц.
    /// Собираются один раз, используются везде, можно просто добавлять данные.
    /// </summary>
    public static partial class PageTemplatePresets
    {

        /// <summary>
        /// Генерирует страницу API с метаданными YAML
        /// </summary>
        public static string GenerateApiPage(ApiDocConfig config, string? title = null, string content = "")
        {
            var configClone = new ApiDocConfig
            {
                Layout = config.Layout,
                Title = Escapers.EscapeMarkdown(title ?? config.Title),
                Description = config.Description
            };
            var metadata = YamlHelper.SerializeToString(configClone);
            return $"---\n{metadata}---\n{content}";
        }
        /// <summary>
        /// Генерирует страницу документации с метаданными YAML
        /// </summary>
        public static string GenerateDocPage(string layout, string title, string content = "")
        {
            var configClone = new
            {
                Layout = layout,
                Title = Escapers.EscapeMarkdown(title ?? "")
            };
            var metadata = YamlHelper.SerializeToString(configClone);
            return $"---\n{metadata}---\n{content}";
        }
    
        /// <summary>
        /// Генерирует домашнюю страницу с ссылками на API и документацию
        /// </summary>
        public static string GenerateProjectPage(
            LinkerConfig linkerConfig, GeneratorConfig generatorConfig, NavigationConfig navigationConfig,
            ContentTree? docsTree, ContentTree? apiTree,
            string? title, string baseUrl = ""
        ) {
            var metadata = new ProjectPageMetadata
            {
                Title = Escapers.EscapeMarkdown(title ?? "Unnamed Project"),
                DocsLink = $"{navigationConfig.BaseUrl}/{baseUrl}/{linkerConfig.DocsPath}/",
                ApiLink = $"{navigationConfig.BaseUrl}/{baseUrl}/{linkerConfig.ApiPath}/",
                DocsPath = linkerConfig.DocsPath,
                ApiPath = linkerConfig.ApiPath,
                Layout = generatorConfig.ProjectTemplateName,
                ApiElementCount = CountPages(apiTree),
                DocsPageCount = CountPages(docsTree, generatorConfig),
                DocsHeadingCount = CountHeadings(docsTree, generatorConfig),
                DocsHasContent = !string.IsNullOrEmpty(docsTree?.Content),
                ApiHasContent = !string.IsNullOrEmpty(apiTree?.Content),
                GeneratedAtUtc = DateTime.UtcNow
            };

            var sb = new StringBuilder();
        
            sb.AppendLine("---");
            sb.Append(YamlHelper.SerializeToString(metadata));
            sb.AppendLine("---");
            return sb.ToString();
        }
    

        /// <summary>
        /// Метаданные для домашней страницы, передаваемые в шаблон через YAML
        /// </summary>
        private class ProjectPageMetadata
        {
            public string Title { get; set; } = string.Empty;
            public string Layout { get; set; } = string.Empty;
            public string DocsLink { get; set; } = string.Empty;
            public string ApiLink { get; set; } = string.Empty;
            public string DocsPath { get; set; } = string.Empty;
            public string ApiPath { get; set; } = string.Empty;
            public int ApiElementCount { get; set; }
            public int DocsPageCount { get; set; }
            public int DocsHeadingCount { get; set; }
            public bool DocsHasContent { get; set; }
            public bool ApiHasContent { get; set; }
            public DateTime GeneratedAtUtc { get; set; }
        }

        /// <summary>
        /// Посчитывает число Markdown страниц в дереве контента
        /// </summary>
        /// <param name="tree">Корневое дерево документации</param>
        /// <param name="config">Конфигурация генератора для разрешения индексных файлов</param>
        /// <returns>Количество страниц в дереве</returns>
        private static int CountPages(ContentTree? tree, GeneratorConfig? config = null)
        {
            if (tree == null) return 0;
            if (config != null && config.IndexPageNames.Contains($"{tree.Name}.md")) return 0;
            return 1 + tree.Children.Values.Sum(t => CountPages(t, config));
        }

        /// <summary>
        /// Посчитывает поновю количество Markdown заголовков
        /// </summary>
        /// <param name="tree">Корневое дерево документации</param>
        /// <param name="config">Конфигурация для фильтрации индексных страниц</param>
        /// <returns>Количество заголовков</returns>
        private static int CountHeadings(ContentTree? tree, GeneratorConfig? config = null)
        {
            if (tree == null) return 0;
            if (config != null && config.IndexPageNames.Contains($"{tree.Name}.md")) return 0;
            var count = 0;
            if (!string.IsNullOrEmpty(tree.Content))
            {
                var headers = HeadingsRegex().Matches(tree.Content);
                count += headers.Count;
            }
            count += tree.Children.Values.Sum(child => CountHeadings(child, config));
            return count;
        }

        /// <summary>
        /// Регулярное выражение для пооска Markdown заголовков
        /// </summary>
        /// <returns>Роскомпилированное регулярное выражение</returns>
        [GeneratedRegex(@"^#\s+", RegexOptions.Multiline)]
        private static partial Regex HeadingsRegex();

        public static string GenerateHomePage(
            List<LoadedProject> projects, Navigation navigation, 
            NavigationConfig navigationConfig, GeneratorConfig? config = null,
            string title = "GuidingTurtle Home")
        {
            var enrichedProjects = projects.Select(p => new
            {
                p.Name,
                p.Type,
                p.Version,
                p.Description,
                p.Homepage,
                ApiUrl = HasNavigationChild(navigation, p.Name, "api") ? $"{navigationConfig.BaseUrl}/{p.Name}/api/" : null,
                DocsUrl = HasNavigationChild(navigation, p.Name, "docs") ? $"{navigationConfig.BaseUrl}/{p.Name}/docs/" : null
            }).ToList();

            var metadata = new
            {
                Title = title,
                Layout = config?.HomeTemplateName ?? "home",
                Projects = enrichedProjects
            };
            var sb = new StringBuilder();
            sb.AppendLine("---");
            sb.Append(YamlHelper.SerializeToString(metadata));
            sb.AppendLine("---");
            return sb.ToString();
        }

        /// <summary>
        /// Проверяет, имеет ли проект ребёнка с указанным названием
        /// </summary>
        /// <param name="navigation">Навигационное дерево</param>
        /// <param name="projectName">Название проекта</param>
        /// <param name="childName">Название ожидаемого ребёнка</param>
        /// <returns>true если ребёнок обнаружен</returns>
        private static bool HasNavigationChild(Navigation navigation, string projectName, string childName)
        {
            var projectNode = navigation.Root.Children.FirstOrDefault(n => n.Title == projectName);
            return projectNode?.Children != null && projectNode.Children.Any(c => c.Href?.EndsWith($"{childName}/", StringComparison.OrdinalIgnoreCase) ?? false);
        }
    }
}
