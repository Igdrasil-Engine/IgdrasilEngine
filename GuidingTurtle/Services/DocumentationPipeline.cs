using GuidingTurtle.Configuration;
using GuidingTurtle.Models;
using GuidingTurtle.Services.Code;
using GuidingTurtle.Utils;
using IgdrasilLogging.Engine.Logging;

namespace GuidingTurtle.Services
{
    /// <summary>
    /// Главный пайплайн для построения полной документации
    /// Оркестрирует работу всех сервисов: загрузка проекта, линкинг, навигация, поиск, генерация HTML
    /// </summary>
    public class DocumentationPipeline
    {
        /// <summary>
        /// Логгер для диагностических и информационных сообщений
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Конфигурация анализа исходного кода C#
        /// </summary>
        private readonly ApiConfig _apiConfig;

        /// <summary>
        /// Метаданные проекта (имя, описание)
        /// </summary>
        private readonly ProjectConfig _projectConfig;

        /// <summary>
        /// Конфигурация процесса генерации (пути, имена шаблонов)
        /// </summary>
        private readonly GeneratorConfig _generatorConfig;

        /// <summary>
        /// Конфигурация связывания документации и API
        /// </summary>
        private readonly LinkerConfig _linkerConfig;

        /// <summary>
        /// Путь к файлу конфигурации для отладки
        /// </summary>
        private readonly string? _configPath;

        /// <summary>
        /// Сервис загрузки и преобразования исходного кода в ContentTree
        /// </summary>
        private readonly ProjectConverter _projectConverter;

        /// <summary>
        /// Сервис загрузки Markdown документации из файловой системы
        /// </summary>
        private readonly MarkdownLoader _markdownLoader;

        /// <summary>
        /// Сервис связывания API и Markdown документации в единое дерево
        /// </summary>
        private readonly DocumentationLinker _documentationLinker;

        /// <summary>
        /// Сервис построения навигационного дерева для пользовательского интерфейса
        /// </summary>
        private readonly NavigationService _navigationService;

        /// <summary>
        /// Сервис генерации поискового индекса для полнотекстового поиска
        /// </summary>
        private readonly SearchIndexBuilder _searchIndexBuilder;

        /// <summary>
        /// Сервис рендеринга HTML из Markdown с использованием Scriban шаблонов
        /// </summary>
        private readonly HtmlGenerator _htmlGenerator;
        private NavigationConfig _navigationConfig;

        public DocumentationPipeline(
            ILogger logger,
            ApiConfig apiConfig,
            ProjectConfig projectConfig,
            GeneratorConfig generatorConfig,
            LinkerConfig linkerConfig,
            NavigationConfig navigationConfig,
            string? configPath = null)
        {
            _logger = logger;
            _apiConfig = apiConfig;
            _projectConfig = projectConfig;
            _generatorConfig = generatorConfig;
            _navigationConfig = navigationConfig;
            _linkerConfig = linkerConfig;
            _configPath = configPath;

            _projectConverter = new ProjectConverter(logger, apiConfig, projectConfig);
            _markdownLoader = new MarkdownLoader(generatorConfig);
            _documentationLinker = new DocumentationLinker(linkerConfig, generatorConfig, navigationConfig);
            _navigationService = new NavigationService(logger, linkerConfig, generatorConfig, navigationConfig);
            _searchIndexBuilder = new SearchIndexBuilder(logger, navigationConfig);
            _htmlGenerator = new HtmlGenerator(logger, generatorConfig);
        }

        /// <summary>
        /// Запускает полный пайплайн генерации документации
        /// Загружает все проекты из solution/csproj и обрабатывает каждый отдельно
        /// </summary>
        public async Task<bool> GenerateDocumentationAsync(string outputPath)
        {
            try
            {
                _logger.Info("╔════════════════════════════════════════════════════════════════╗");
                _logger.Info("║           Starting Documentation Generation Pipeline           ║");
                _logger.Info("╚════════════════════════════════════════════════════════════════╝");

                // Загружаем все проекты из solution или отдельный проект
                _logger.Info("");
                _logger.Info("▶ Stage 0: Loading Projects");
                _logger.Info(new string('─', 64));

                var projects = await _projectConverter.LoadProjectsAsync(_configPath);
                if (projects.Count == 0)
                {
                    _logger.Error("No projects loaded");
                    return false;
                }

                _logger.Info($"✓ Loaded {projects.Count} project(s)");

                // Обрабатываем каждый проект отдельно
                var allSearchIndex = new List<SearchIndexBuilder.SearchEntry>();
                var rootTree = new ContentTree { Children = new Dictionary<string, ContentTree>() };


                List<(Func<Navigation, Task<bool>> render, NavigationNode node)> projectRenderers = [];
                foreach (var project in projects)
                {
                    _logger.Info("");
                    _logger.Info($"▶ Processing Project: {project.Name}");
                    _logger.Info(new string('─', 64));

                    var projectOutput = Path.Combine(outputPath, project.Name);
                    Directory.CreateDirectory(projectOutput);

                    // Обрабатываем этот проект
                    var (success, render, node) = await ProcessProjectAsync(project, projectOutput, rootTree, allSearchIndex);
                    if (!success)
                        _logger.Warning($"Failed to process project {project.Name}, continuing with next");
                    else {
                        _logger.Info($"✓ Finished processing project {project.Name}");
                        projectRenderers.Add((render!, node!));
                    }
                }
            
                // Строим глобальную навигацию
                _logger.Info("");
                _logger.Info("▶ Stage 1: Building Global Navigation");
                var navigation = new Navigation{
                    Root = new NavigationNode
                    {
                        Title = _projectConfig.Name,
                        Type = NavigationNodeType.Root,
                        Href = $"{_navigationConfig.BaseUrl}/",
                        Icon = "🏠",
                        Children = [.. projectRenderers.Select(pr => pr.node)]
                    }
                };
                _logger.Info("✓ Global navigation built");

                _logger.Info("");
                _logger.Info("▶ Stage 2: Generating HTML Documentation");
                List<Task> tasks = [];
                foreach (var (render, _) in projectRenderers)
                    tasks.Add(render(navigation));
                Task.WaitAll([.. tasks]);
                _logger.Info("✓ HTML Documentation generated");
            
                _logger.Info("");
                _logger.Info("▶ Stage 3: Generating Home Page");
                var homePagePath = Path.Combine(outputPath, "index.html");
                navigation.CurrentPageId = navigation.Root.Id;
                var homePageContent = await _htmlGenerator.RenderPage(
                    PageTemplatePresets.GenerateHomePage(
                        projects,
                        navigation,
                        _navigationConfig,
                        _generatorConfig,
                        _projectConfig.Name
                    ), navigation);
                await File.WriteAllTextAsync(homePagePath, homePageContent);

                // Генерируем глобальный поисковый индекс
                _logger.Info("");
                _logger.Info("▶ Stage 4: Generating Global Search Index");
                var globalIndexPath = Path.Combine(outputPath, "search-index.json");
                await _searchIndexBuilder.SaveIndexAsync(allSearchIndex, globalIndexPath);
                _logger.Info($"✓ Global search index generated at {globalIndexPath}");

                // Генерируем JavaScript скрипт поиска
                _logger.Info("");
                _logger.Info("▶ Stage 5: Generating Search Script");
                var searchScriptPath = Path.Combine(outputPath, "search.js");
                await _searchIndexBuilder.GenerateSearchScriptAsync(searchScriptPath);
                _logger.Info($"✓ Search script generated at {searchScriptPath}");

                _logger.Info("");
                _logger.Info("╔════════════════════════════════════════════════════════════════╗");
                _logger.Info("║                   ✅ Pipeline Completed Successfully           ║");
                _logger.Info("╚════════════════════════════════════════════════════════════════╝");

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error($"❌ Pipeline failed with error: {ex.Message}");
                _logger.Error(ex.StackTrace ?? "");
                return false;
            }
        }

        /// <summary>
        /// Обрабатывает один проект: загружает API, документацию, генерирует HTML
        /// </summary>
        private async Task<(bool success, Func<Navigation, Task<bool>>? render, NavigationNode? node)> ProcessProjectAsync(LoadedProject project, string projectOutputPath, 
            ContentTree rootTree, List<SearchIndexBuilder.SearchEntry> allSearchIndex)
        {
            try
            {
                // Этап 1: Построение API дерева для проекта
                _logger.Info("  ▶ Stage 1: Building API Tree");

                var apiTree = _projectConverter.ConvertToApiTreeAsync(project);
                _logger.Info($"  ✓ API tree built with {CountTreeNodes(apiTree)} nodes");

                // Этап 2: Загрузка документации проекта
                _logger.Info("  ▶ Stage 2: Loading Project Documentation");

                var docsTree = LoadProjectDocumentation(project);
                if (docsTree == null)
                {
                    _logger.Debug($"  ℹ No documentation found for {project.Name}");
                }
                else
                {
                    _logger.Info($"  ✓ Documentation loaded with {CountTreeNodes(docsTree)} nodes");
                }

                // Этап 3: Связывание API и документации
                _logger.Info("  ▶ Stage 3: Linking API and Documentation");

                var linkedTree = LinkDocumentation(apiTree, docsTree, project.Name);
                _logger.Info($"  ✓ Linked with {linkedTree.Children.Count} sections");

                // Этап 4: Построение навигации
                _logger.Info("  ▶ Stage 4: Building Navigation");

                var navigationNode = BuildNavigation(linkedTree, project.Name);

                // Этап 5: Построение поискового индекса
                _logger.Info("  ▶ Stage 5: Generating Search Index");

                var projectSearchIndex = _searchIndexBuilder.GenerateIndex(apiTree, project.Name);
                allSearchIndex.AddRange(projectSearchIndex);
                _logger.Info($"  ✓ Generated {projectSearchIndex.Count} search entries");
        
            
                var renderAction = new Func<Navigation, Task<bool>>(async navigation =>
                {
                    await GenerateHtmlAsync(linkedTree, navigation, projectOutputPath);
                    _logger.Info($"  ✓ HTML generated to {projectOutputPath}");
                    return true;
                });
                // Добавляем проект в корневое дерево
                rootTree.Children[project.Name] = linkedTree;

                return (true, renderAction, navigationNode);
            }
            catch (Exception ex)
            {
                _logger.Error($"  ❌ Error processing project {project.Name}: {ex.Message}");
                return (false, null, null);
            }
        }

        /// <summary>
        /// Загружает документацию для проекта (относительно пути проекта)
        /// </summary>
        private ContentTree? LoadProjectDocumentation(LoadedProject project)
        {
            if (string.IsNullOrEmpty(_generatorConfig.ContentPath))
                return null;

            var contentPath = _generatorConfig.ContentPath;
            if (!Path.IsPathRooted(contentPath))
            {
                contentPath = Path.Combine(project.RootPath, contentPath);
            }

            if (!Directory.Exists(contentPath))
            {
                _logger.Debug($"  Documentation path does not exist: {contentPath}");
                return null;
            }

            try
            {
                return _markdownLoader.Load(contentPath);
            }
            catch (Exception ex)
            {
                _logger.Warning($"  Error loading documentation: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Загружает документацию из файлов
        /// </summary>
        /// <summary>
        /// Связывает API и документацию через линкер
        /// </summary>
        private ContentTree LinkDocumentation(ContentTree? apiTree, ContentTree? docsTree, string? title = null)
        {
            _logger.Debug("Linking API and documentation trees");

            try
            {
                var linkedTree = _documentationLinker.Link(docsTree, apiTree, title, title ?? "");
                return linkedTree;
            }
            catch (Exception ex)
            {
                _logger.Warning($"Error linking documentation: {ex.Message}");
                return new ContentTree
                {
                    Content = apiTree?.Content,
                    Children = new Dictionary<string, ContentTree>
                    {
                        [_linkerConfig.ApiPath] = apiTree
                    }
                };
            }
        }

        /// <summary>
        /// Строит дерево навигации из связанного дерева
        /// </summary>
        private NavigationNode BuildNavigation(ContentTree linkedTree, string projectName)
        {
            _logger.Debug("Building navigation from linked tree");

            try
            {
                var navigation = _navigationService.BuildNavigation(linkedTree, projectName);
                return navigation;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error building navigation: {ex.Message}");
                return new NavigationNode();
            }
        }

        /// <summary>
        /// Генерирует HTML документацию и сохраняет файлы
        /// </summary>
        private async Task GenerateHtmlAsync(ContentTree linkedTree, Navigation navigation, string outputPath)
        {
            _logger.Debug($"Generating HTML to: {outputPath}");

            try {
                // Генерируем HTML страницы
                var nav = navigation.Root.Children.FirstOrDefault(n => n.ContentTreeName == linkedTree.Name);
                await GenerateHtmlPagesAsync(linkedTree, navigation, nav, outputPath);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error generating HTML: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Рекурсивно генерирует HTML страницы из дерева
        /// </summary>
        private async Task GenerateHtmlPagesAsync(ContentTree tree, Navigation navigation, NavigationNode? nav, string outputPath)
        {
            _logger.Debug("Rendering HTML pages from content tree");

            if (string.IsNullOrEmpty(tree.Content))
            {
                _logger.Debug("Empty content tree node, skipping");
                return;
            }

            try
            {
                // Генерируем главную страницу
                navigation.CurrentPageId = nav?.Id ?? string.Empty;
                var htmlContent = await _htmlGenerator.RenderPage(tree.Content, navigation);

                var mainPagePath = Path.Combine(outputPath, "index.html");
                Directory.CreateDirectory(outputPath);
                await File.WriteAllTextAsync(mainPagePath, htmlContent);
                if (_generatorConfig.Debug) {
                    var debugPath = Path.Combine(outputPath, "index.md");
                    await File.WriteAllTextAsync(debugPath, tree.Content);
                }

                _logger.Debug($"Generated main page: {mainPagePath}");

                // Рекурсивно генерируем страницы для подразделов
                var nodeIndex = 0;
                foreach (var (sectionName, sectionTree) in tree.Children)
                {
                    nodeIndex++;
                    _logger.Debug($"Generating section {nodeIndex}/{tree.Children.Count}: {sectionName}");
                    nav = nav?.Children.FirstOrDefault(n => n.ContentTreeName == sectionName);
                    await GenerateSectionPagesAsync(sectionTree, sectionName, navigation, nav, outputPath);
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Error rendering HTML pages: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Генерирует страницы для раздела документации
        /// </summary>
        private async Task GenerateSectionPagesAsync(ContentTree sectionTree, string sectionName, 
            Navigation navigation, NavigationNode? nav, string outputPath)
        {
            var sectionPath = Path.Combine(outputPath, Escapers.SanitizePath(sectionName));
            Directory.CreateDirectory(sectionPath);

            // Генерируем главную страницу раздела
            if (!string.IsNullOrEmpty(sectionTree.Content))
            {
                try
                {
                    navigation.CurrentPageId = nav?.Id ?? string.Empty;
                    var htmlContent = await _htmlGenerator.RenderPage(sectionTree.Content, navigation);
                    var pagePath = Path.Combine(sectionPath, "index.html");
                    await File.WriteAllTextAsync(pagePath, htmlContent);
                    if (_generatorConfig.Debug) {
                        var debugPath = Path.Combine(sectionPath, "index.md");
                        await File.WriteAllTextAsync(debugPath, sectionTree.Content);
                    }
                    _logger.Debug($"Generated section page: {pagePath}");
                }
                catch (Exception ex)
                {
                    _logger.Warning($"Error generating section page for {sectionName}: {ex.Message}");
                }
            }

            // Рекурсивно генерируем подстраницы
            var itemIndex = 0;
            foreach (var (itemName, itemTree) in sectionTree.Children)
            {
                itemIndex++;
                _logger.Debug($"  Generating item {itemIndex}/{sectionTree.Children.Count}: {itemName}");
                nav = nav?.Children.FirstOrDefault(n => n.ContentTreeName == itemName);
                await GenerateSectionPagesAsync(itemTree, itemName, navigation, nav, sectionPath);
            }
        }

        /// <summary>
        /// Подсчитывает количество узлов в дереве
        /// </summary>
        private int CountTreeNodes(ContentTree tree)
        {
            int count = 1;
            foreach (var child in tree.Children.Values)
            {
                count += CountTreeNodes(child);
            }
            return count;
        }
    }
}
