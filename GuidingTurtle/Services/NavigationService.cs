using GuidingTurtle.Configuration;
using GuidingTurtle.Models;
using GuidingTurtle.Utils;
using IgdrasilLogging.Engine.Logging;

namespace GuidingTurtle.Services
{
    /// <summary>
    /// Сервис для построения дерева навигации на основе связанного ContentTree после DocumentationLinker
    /// Преобразует структурированное дерево (API + документация) в навигационное дерево
    /// </summary>
    public class NavigationService
    {
        private readonly ILogger _logger;
        private readonly LinkerConfig _linkerConfig;
        private readonly GeneratorConfig _generatorConfig;
        private readonly NavigationConfig _navigationConfig;

        /// <summary>
        /// Сервис для построения дерева навигации на основе связанного ContentTree после DocumentationLinker
        /// Преобразует структурированное дерево (API + документация) в навигационное дерево
        /// </summary>
        public NavigationService(ILogger logger, LinkerConfig linkerConfig, GeneratorConfig generatorConfig, NavigationConfig navigationConfig)
        {
            _logger = logger;
            _linkerConfig = linkerConfig;
            _generatorConfig = generatorConfig;
            _navigationConfig = navigationConfig;
        }

        /// <summary>
        /// Логгер для отладочных и информационных сообщений
        /// </summary>
        private ILogger Logger => _logger;

        /// <summary>
        /// Конфигурация линкера с путями API и документации
        /// </summary>
        private LinkerConfig LinkerConfig => _linkerConfig;

        /// <summary>
        /// Конфигурация генератора с параметрами вывода
        /// </summary>
        private GeneratorConfig GeneratorConfig => _generatorConfig;

        /// <summary>
        /// Строит дерево навигации из связанного ContentTree (результат DocumentationLinker)
        /// </summary>
        public NavigationNode BuildNavigation(ContentTree linkedTree, string projectName)
        {
            _logger.Info("Building navigation tree from linked documentation");
            var navigation = new NavigationNode
            {
                Title = Escapers.EscapeMarkdown(projectName),
                Type = NavigationNodeType.Project,
                Icon = "📁",
                Href = $"{_navigationConfig.BaseUrl}/{projectName}/"
            };

            if (linkedTree == null || linkedTree.Children.Count == 0)
            {
                _logger.Warning("Linked tree is empty, returning empty navigation");
                return navigation;
            }

            // Ищем разделы API и документации в результате линкера
            foreach (var (sectionKey, sectionTree) in TreeChildOrdering(linkedTree))
            {
                if (sectionKey == _linkerConfig.ApiPath)
                {
                    _logger.Debug($"Building API navigation for path: {_linkerConfig.ApiPath}");
                    BuildApiNavigation(navigation, sectionTree, projectName);
                }
                else if (sectionKey == _linkerConfig.DocsPath)
                {
                    _logger.Debug($"Building documentation navigation for path: {_linkerConfig.DocsPath}");
                    BuildDocsNavigation(navigation, sectionTree, projectName);
                }
            }

            var totalItems = CountNavigationItems(navigation);
            _logger.Info($"Navigation tree built successfully with {totalItems} items");
            return navigation;
        }

        /// <summary>
        /// Строит часть навигации для API раздела
        /// </summary>
        private void BuildApiNavigation(NavigationNode navigation, ContentTree apiTree, string projectName)
        {
            var rootPath = $"{_navigationConfig.BaseUrl}/{projectName}/{_linkerConfig.ApiPath}";
            var apiNode = new NavigationNode
            {
                Title = "API Reference",
                Type = NavigationNodeType.Category,
                Icon = "📚",
                Href = $"{rootPath}/"
            };

            _logger.Debug($"Processing {apiTree.Children.Count} API namespaces");
            // Строим namespace'ы
            foreach (var (namespaceName, namespaceTree) in TreeChildOrdering(apiTree))
            {
                _logger.Debug($"  Building API namespace: {namespaceName}");
                var namespaceNode = BuildNamespaceNode(namespaceName, namespaceTree, rootPath);
                apiNode.Children.Add(namespaceNode);
            }

            if (apiNode.Children.Count > 0)
            {
                _logger.Debug($"API Reference section added with {apiNode.Children.Count} namespaces");
                navigation.Children.Add(apiNode);
            }
            else
                _logger.Warning("API Reference section is empty");
        }

        private NavigationNode BuildNamespaceNode(string namespaceName, ContentTree namespaceTree, string projectPath)
        {
            var path = $"{projectPath}/{Escapers.SanitizePath(namespaceName)}";
            var node = new NavigationNode
            {
                Title = Escapers.EscapeMarkdown(namespaceName),
                Type = NavigationNodeType.Api,
                Href = $"{path}/"
            };

            // Добавляем элементы в namespace
            foreach (var (itemName, itemTree) in TreeChildOrdering(namespaceTree))
                node.Children.Add(BuildNamespaceNode(itemName, itemTree, path));
            return node;
        }

        /// <summary>
        /// Строит часть навигации для документации раздела
        /// </summary>
        private void BuildDocsNavigation(NavigationNode navigation, ContentTree docsTree, string projectName)
        {
            var rootPath = $"{_navigationConfig.BaseUrl}/{projectName}/{_linkerConfig.DocsPath}";
            var docsNode = new NavigationNode
            {
                Title = "Documentation",
                Type = NavigationNodeType.Category,
                Icon = "📖",
                Href = $"{rootPath}/"
            };

            _logger.Debug($"Processing {docsTree.Children.Count} documentation pages");
            var hasIndexPage = false;
            // Строим иерархию документации
            foreach (var (docName, docTree) in TreeChildOrdering(docsTree))
            {
                _logger.Debug($"  Building API namespace: {docName}");
                if (_generatorConfig.IndexPageNames.Contains(docName))
                {
                    hasIndexPage = true;
                    continue;
                }
                var namespaceNode = BuildDocsNode(docName, docTree, rootPath);
                if (namespaceNode != null)
                    docsNode.Children.Add(namespaceNode);
            }

            if (docsNode.Children.Count > 0 || hasIndexPage)
            {
                _logger.Debug($"Documentation section added with {docsNode.Children.Count} pages");
                navigation.Children.Add(docsNode);
            }
            else
                _logger.Warning("Documentation section is empty");
        }

        /// <summary>
        /// Остроит жывую навигацию для документации
        /// </summary>
        /// <param name="docName">Название документа или наработов документа</param>
        /// <param name="docTree">Дерево с насодительными документами</param>
        /// <param name="projectPath">Базовый путь для построения ссылок</param>
        /// <returns>Остроенный узел навигации</returns>
        private NavigationNode? BuildDocsNode(string docName, ContentTree docTree, string projectPath)
        {
            var path = $"{projectPath}/{Escapers.SanitizePath(docName)}";
            if (docTree.Content == null && docTree.Children.Count == 0)
            {
                _logger.Warning($"Document '{docName}' has no content and no children, skipping");
                return null;
            }
            var docContent = docTree.Content ?? string.Empty;
            var properties = YamlHelper.ExtractAndLoadFromText(ref docContent, false);
            var node = new NavigationNode
            {
                Title = Escapers.EscapeMarkdown(properties.TryGetValue("title", out var titleObj) 
                                                && titleObj is string titleStr 
                                                && !string.IsNullOrWhiteSpace(titleStr)
                    ? titleStr
                    : docName),
                Type = docTree.Children.Count == 0 ? NavigationNodeType.Page : NavigationNodeType.Section,
                Href = $"{path}/"
            };

            // Добавляем элементы в namespace
            foreach (var (itemName, itemTree) in TreeChildOrdering(docTree))
            {
                var childNode = BuildDocsNode(itemName, itemTree, path);
                if (childNode != null)
                    node.Children.Add(childNode);
            }
            return node;
        }

        private static IOrderedEnumerable<KeyValuePair<string, ContentTree>> TreeChildOrdering(
            ContentTree docTree
        ) => docTree.Children.OrderBy(x => x.Value.Order);

        /// <summary>
        /// Посчитывает общее количество элементов в дереве навигации
        /// </summary>
        /// <param name="node">Корневой узел дерева</param>
        /// <returns>Общее количество элементов включая все дочерние</returns>
        private static int CountNavigationItems(NavigationNode node)
        {
            int count = 0;
            foreach (var child in node.Children)
            {
                count += 1 + CountNavigationItems(child);
            }
            return count;
        }
    }
}
