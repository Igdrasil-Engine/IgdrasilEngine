using System.Text.RegularExpressions;
using GuidingTurtle.Configuration;
using GuidingTurtle.Models;

namespace GuidingTurtle.Services
{
    /// <summary>
    /// Линкер для создания связей между API документацией и markdown документацией
    /// Позволяет автоматически генерировать перекрёстные ссылки между документами
    /// </summary>
    public partial class DocumentationLinker
    {
        private readonly LinkerConfig _linkerConfig;
        private readonly GeneratorConfig _generatorConfig;
        private readonly NavigationConfig _navigationConfig;

        /// <summary>
        /// Линкер для создания связей между API документацией и markdown документацией
        /// Позволяет автоматически генерировать перекрёстные ссылки между документами
        /// </summary>
        public DocumentationLinker(LinkerConfig linkerConfig, 
            GeneratorConfig generatorConfig,
            NavigationConfig navigationConfig)
        {
            _linkerConfig = linkerConfig;
            _generatorConfig = generatorConfig;
            _navigationConfig = navigationConfig;
        }

        /// <summary>
        /// Создаёт связанное дерево документации с ссылками между API и markdown документацией
        /// </summary>
        /// <param name="docsTree">Дерево документации в формате markdown</param>
        /// <param name="apiTree">Дерево документации API</param>
        /// <param name="title">Название проекта</param>
        /// <returns>Связанное дерево документации с добавленными ссылками</returns>
        public ContentTree Link(ContentTree? docsTree, ContentTree? apiTree, string? title, string baseUrl = "")
        {
            var linkedDocs = docsTree;
            var linkedApi = apiTree;

            if (docsTree != null && apiTree != null)
            {
                if (_linkerConfig.EnableApiMarkdownLinks)
                    linkedDocs = LinkDocsToApi(docsTree, apiTree, baseUrl);

                if (_linkerConfig.EnableMarkdownApiLinks)
                    linkedApi = LinkApiToDocs(apiTree, docsTree, baseUrl);
            }
            if (linkedApi?.Content != null) 
                linkedApi.Content = ReplaceSeeTags(linkedApi.Content, baseUrl);

            var link = new ContentTree
            {
                Content = PageTemplatePresets.GenerateProjectPage(_linkerConfig, _generatorConfig, _navigationConfig, linkedDocs, linkedApi, title, baseUrl),
                Children = new Dictionary<string, ContentTree>(),
                Name = title ?? "Project"
            };
            if (linkedDocs != null) link.Children[_linkerConfig.DocsPath] = linkedDocs;
            if (linkedApi != null) link.Children[_linkerConfig.ApiPath] = linkedApi;
            return link;
        }

        /// <summary>
        /// Добавляет ссылки на markdown-документацию в API дерево (через doc-маркер в <see>)
        /// </summary>
        private ContentTree LinkApiToDocs(ContentTree apiTree, ContentTree docsTree, string baseUrl = "")
        {
            if (string.IsNullOrEmpty(apiTree.Content))
                return apiTree;

            // Конвертируем ссылки вида <see cref="path.doc"> в markdown ссылки на документы
            var content = ReplaceDocSeeTags(apiTree.Content, baseUrl);

            return new ContentTree
            {
                Content = content,
                Children = apiTree.Children,
                Name = apiTree.Name,
                Order = apiTree.Order
            };
        }

        /// <summary>
        /// Добавляет ссылки на API документацию в markdown дерево
        /// Ищет паттерны [<name>] и преобразует их в полноценные markdown-ссылки [name](url)
        /// </summary>
        private ContentTree LinkDocsToApi(ContentTree docsTree, ContentTree apiTree, string baseUrl = "")
        {
            if (string.IsNullOrEmpty(docsTree.Content))
                return docsTree;

            var content = docsTree.Content;
            var apiLinks = BuildApiLinkMap(apiTree, baseUrl, currentPath: string.Empty);

            // Ищем экранированные паттерны [<name>] и преобразуем в полноценные ссылки
            foreach (var (name, link) in apiLinks.OrderByDescending(x => x.Key.Length))
                content = Regex.Replace(
                    content,
                    $@"\[<{Regex.Escape(name)}>]",
                    $"[{name}]({link})",
                    RegexOptions.IgnoreCase
                );
        

            return new ContentTree
            {
                Content = content,
                Children = docsTree.Children,
                Name = docsTree.Name,
                Order = docsTree.Order
            };
        }

        /// <summary>
        /// Строит карту ссылок для API по именам узлов (имя файла), а не по заголовкам
        /// </summary>
        private Dictionary<string, string> BuildApiLinkMap(ContentTree tree, string baseUrl, string currentPath, string? segmentName = null)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            // Имя узла: предпочтительно Name, иначе переданное имя сегмента (ключ словаря)
            var nodeName = string.IsNullOrEmpty(tree.Name) ? segmentName : tree.Name;

            // Текущий путь формируется из имени узла
            var nextPath = string.IsNullOrEmpty(nodeName)
                ? currentPath
                : string.IsNullOrEmpty(currentPath)
                    ? SanitizePath(nodeName)
                    : $"{currentPath}/{SanitizePath(nodeName)}";

            if (!string.IsNullOrEmpty(nodeName))
            {
                var link = $"{_navigationConfig.BaseUrl}/{baseUrl}/{_linkerConfig.ApiPath}/{nextPath}".Replace("//", "/");
                map[nodeName] = link;
            }

            foreach (var child in tree.Children)
            {
                var childMap = BuildApiLinkMap(child.Value, baseUrl, nextPath, child.Key);
                foreach (var (k, v) in childMap)
                    map[k] = v;
            }

            return map;
        }

        /// <summary>
        /// Нормализует строку в путь (для ссылок)
        /// </summary>
        private string SanitizePath(string value)
        {
            var lower = value.ToLowerInvariant();
            // заменяем все не буквенно-цифровые на '-'
            lower = Regex.Replace(lower, @"[^a-z0-9]+", "-");
            return lower.Trim('-');
        }

        /// <summary>
        /// Заменяет <see cref="..."/> на экранированные ссылки [<label>] для последующей обработки
        /// </summary>
        private string ReplaceSeeTags(string content, string baseUrl)
        {
            return SeeTagMatcher().Replace(content, match =>
            {
                var raw = match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value;
                if (string.IsNullOrWhiteSpace(raw))
                    return match.Value;

                var label = ExtractSeeLabel(raw);
                return $"[<{label}>]";
            });
        }

        /// <summary>
        /// Приводит cref/href из <see> к имени файла (берём последний сегмент без префиксов)
        /// </summary>
        private string ExtractSeeLabel(string raw)
        {
            var clean = raw.Trim();

            if (clean.Length > 2 && clean[1] == ':' && char.IsLetter(clean[0]))
                clean = clean.Substring(2); // снимаем префикс T:, M: и т.д.

            // убираем generic указатели типа ``1
            var tickIndex = clean.IndexOf('`');
            if (tickIndex >= 0)
                clean = clean[..tickIndex];

            // берём последний сегмент пути/неймспейса
            var lastDot = clean.LastIndexOf('.');
            if (lastDot >= 0 && lastDot < clean.Length - 1)
                clean = clean[(lastDot + 1)..];

            return clean;
        }

        /// <summary>
        /// Заменяет <see cref/href="...doc"> на ссылки в документации (док-маркер из конфигурации)
        /// </summary>
        private string ReplaceDocSeeTags(string content, string baseUrl)
        {
            var marker = _linkerConfig.DocReferenceMarker;
            if (string.IsNullOrWhiteSpace(marker))
                return content;

            return SeeTagMatcher().Replace(content, match =>
            {
                var raw = match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value;
                if (string.IsNullOrWhiteSpace(raw))
                    return match.Value;

                if (!raw.EndsWith(marker, StringComparison.OrdinalIgnoreCase))
                    return match.Value;

                var withoutMarker = raw[..^marker.Length].TrimEnd('/', '\\');
                if (string.IsNullOrEmpty(withoutMarker))
                    return match.Value;

                var segments = withoutMarker
                    .Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries)
                    .Select(SanitizePath)
                    .Where(s => !string.IsNullOrEmpty(s))
                    .ToArray();

                if (segments.Length == 0)
                    return match.Value;

                var relPath = string.Join('/', segments);
                var label = segments[^1];

                return $"[<{label}>]";
            });
        }

        [GeneratedRegex(@"<see\s+[^>]*?(?:cref|href)\s*=\s*""([^""]+)""[^>]*?/?>|<see\s+[^>]*?(?:cref|href)\s*=\s*'([^']+)'[^>]*?/?>", RegexOptions.IgnoreCase)]
        private static partial Regex SeeTagMatcher();
    }
}