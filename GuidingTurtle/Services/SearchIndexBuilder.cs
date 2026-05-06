using System.Text.Json;
using System.Text.RegularExpressions;
using GuidingTurtle.Configuration;
using GuidingTurtle.Models;
using IgdrasilLogging.Engine.Logging;

namespace GuidingTurtle.Services
{
    /// <summary>
    /// Сервис для построения поискового индекса на основе ContentTree
    /// Генерирует поисковый индекс в формате, совместимом с client-side поиском
    /// </summary>
    public class SearchIndexBuilder
    {
        /// <summary>
        /// Логгер для записи информационных и диагностических сообщений
        /// </summary>
        private readonly ILogger _logger;

        public object BaseUrl { get; }

        /// <summary>
        /// Запись в поисковом индексе
        /// </summary>
        public class SearchEntry
        {
            /// <summary>
            /// Заголовок записи (название класса, метода, функции)
            /// </summary>
            public string Title { get; set; } = "";

            /// <summary>
            /// URL на HTML-страницу результата
            /// </summary>
            public string Url { get; set; } = "";

            /// <summary>
            /// Тип записи: api, api-member
            /// </summary>
            public string Type { get; set; } = ""; // "api", "api-member"

            /// <summary>
            /// Namespace, к которому относится запись
            /// </summary>
            public string Project { get; set; } = "";

            /// <summary>
            /// Очищенный текст контента для полнотекстового поиска
            /// </summary>
            public string Content { get; set; } = "";

            /// <summary>
            /// Дополнительные теги для фильтрации и поиска
            /// </summary>
            public List<string> Tags { get; set; } = [];

            /// <summary>
            /// Категория (namespace или раздел)
            /// </summary>
            public string Category { get; set; } = "";
        }

        public SearchIndexBuilder(ILogger logger, NavigationConfig navigationConfig)
        {
            _logger = logger;
            BaseUrl = navigationConfig.BaseUrl;
        }

        /// <summary>
        /// Генерирует поисковый индекс из ContentTree
        /// </summary>
        public List<SearchEntry> GenerateIndex(ContentTree apiTree, string projectName)
        {
            _logger.Info("Starting search index generation");
            var entries = new List<SearchEntry>();

            if (apiTree == null || apiTree.Children.Count == 0)
            {
                _logger.Warning("API tree is empty, search index will be empty");
                return entries;
            }

            _logger.Debug($"Processing {apiTree.Children.Count} namespaces for indexing");
            // Индексируем каждый namespace (первый уровень)
            foreach (var (namespaceName, namespaceTree) in apiTree.Children)
            {
                _logger.Debug($"Indexing namespace: {namespaceName}");
                IndexNamespace(entries, namespaceName, namespaceTree, projectName);
            }

            _logger.Info($"✓ Search index generated with {entries.Count} entries");
            return entries;
        }

        /// <summary>
        /// Индексирует namespace и все элементы в нем
        /// </summary>
        /// <param name="entries">Список записей индекса</param>
        /// <param name="namespaceName">Name of namespace to index</param>
        /// <param name="namespaceTree">Дерево элементов namespace</param>
        private void IndexNamespace(List<SearchEntry> entries, string namespaceName, ContentTree namespaceTree, string projectName)
        {
            _logger.Debug($"  Adding namespace entry: {namespaceName}");
            // Добавляем саму namespace как запись
            entries.Add(new SearchEntry
            {
                Title = namespaceName,
                Url = $"{BaseUrl}/{projectName}/api/{SanitizeNamespace(namespaceName)}/index.html",
                Type = "api",
                Project = namespaceName,
                Content = $"Namespace {namespaceName}",
                Category = "Namespaces",
                Tags = ["namespace"]
            });

            _logger.Debug($"  Indexing {namespaceTree.Children.Count} items in namespace");
            // Индексируем элементы в namespace (классы, интерфейсы и т.д.)
            foreach (var (itemName, itemTree) in namespaceTree.Children)
            {
                IndexItem(entries, namespaceName, itemName, itemTree);
            }
        }

        /// <summary>
        /// Индексирует юнит (class, interface, struct) и его члены
        /// </summary>
        /// <param name="entries">Список записей индекса</param>
        /// <param name="namespaceName">Название namespace</param>
        /// <param name="itemName">Название юнита</param>
        /// <param name="itemTree">Дерево членов юнита</param>
        private void IndexItem(List<SearchEntry> entries, string namespaceName, string itemName, ContentTree itemTree)
        {
            _logger.Debug($"    Indexing API item: {itemName}");
            var content = StripMarkdown(itemTree.Content ?? "");
            var contentPreview = TrimContent(content, 500);

            // Индексируем сам элемент (класс, интерфейс, функция и т.д.)
            entries.Add(new SearchEntry
            {
                Title = itemName,
                Url = $"{BaseUrl}/api/{SanitizeNamespace(namespaceName)}/{SanitizeItemName(itemName)}.html",
                Type = "api",
                Project = namespaceName,
                Content = contentPreview,
                Category = namespaceName,
                Tags = ["class", "interface", "struct", "enum"]
            });

            _logger.Debug($"      Found {itemTree.Children.Count} members in {itemName}");
            // Индексируем члены элемента (методы, свойства и т.д.)
            foreach (var (memberName, memberTree) in itemTree.Children)
            {
                IndexMember(entries, namespaceName, itemName, memberName, memberTree);
            }
        }

        /// <summary>
        /// Индексирует член группы (метод, свойство, событие)
        /// </summary>
        /// <param name="entries">Список записей индекса</param>
        /// <param name="namespaceName">Название namespace</param>
        /// <param name="itemName">Название юнита</param>
        /// <param name="memberName">Название члена</param>
        /// <param name="memberTree">Дерево содержимого члена</param>
        private void IndexMember(List<SearchEntry> entries, string namespaceName, string itemName,
            string memberName, ContentTree memberTree)
        {
            _logger.Debug($"      Adding member: {memberName}");
            var content = StripMarkdown(memberTree.Content ?? "");
            var contentPreview = TrimContent(content, 300);

            entries.Add(new SearchEntry
            {
                Title = $"{itemName}.{memberName}",
                Url = $"{BaseUrl}/api/{SanitizeNamespace(namespaceName)}/{SanitizeItemName(itemName)}.html#{SanitizeItemName(memberName)}",
                Type = "api-member",
                Project = namespaceName,
                Content = contentPreview,
                Category = namespaceName,
                Tags = ["method", "property", "field", "event"]
            });
        }

        /// <summary>
        /// Сохраняет индекс в JSON файл
        /// </summary>
        public async Task SaveIndexAsync(List<SearchEntry> entries, string outputPath)
        {
            _logger.Info($"Saving search index to {outputPath}");
            var directory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                _logger.Debug($"Creating directory: {directory}");
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(entries, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await File.WriteAllTextAsync(outputPath, json);
            _logger.Info($"✓ Search index saved ({entries.Count} entries) to {outputPath}");
        }

        /// <summary>
        /// Генерирует JavaScript файл для client-side поиска
        /// </summary>
        public async Task GenerateSearchScriptAsync(string outputPath)
        {
            _logger.Info($"Generating search script to {outputPath}");
            var directory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                _logger.Debug($"Creating directory: {directory}");
                Directory.CreateDirectory(directory);
            }

            var searchScript = """
                               // Client-side search with UI integration
                               let searchIndex = [];

                               async function loadSearchIndex() {
                                   try {
                                       const response = await fetch('/search-index.json');
                                       searchIndex = await response.json();
                                   } catch (e) {
                                       console.error('Failed to load search index:', e);
                                   }
                               }

                               function search(query) {
                                   if (!query || query.length < 2) return [];
                                   
                                   const lowerQuery = query.toLowerCase();
                                   const terms = lowerQuery.split(' ').filter(t => t.length > 1);
                                   
                                   return searchIndex
                                       .map(entry => {
                                           let score = 0;
                                           
                                           // Заголовок (высокий приоритет)
                                           const titleLower = entry.title.toLowerCase();
                                           if (titleLower === lowerQuery) score += 100;
                                           else if (titleLower.includes(lowerQuery)) score += 50;
                                           
                                           terms.forEach(term => {
                                               if (titleLower.includes(term)) score += 20;
                                           });
                                           
                                           // Контент (низкий приоритет)
                                           const contentLower = entry.content.toLowerCase();
                                           terms.forEach(term => {
                                               const matches = (contentLower.match(new RegExp(term, 'g')) || []).length;
                                               score += matches * 2;
                                           });
                                           
                                           // Теги
                                           if (entry.tags && entry.tags.length > 0) {
                                               entry.tags.forEach(tag => {
                                                   if (tag.toLowerCase().includes(lowerQuery)) score += 30;
                                               });
                                           }
                                           
                                           return { ...entry, score };
                                       })
                                       .filter(e => e.score > 0)
                                       .sort((a, b) => b.score - a.score)
                                       .slice(0, 15);
                               }

                               function initializeSearch() {
                                   const searchInput = document.getElementById('searchInput');
                                   const resultsContainer = document.getElementById('searchResults');
                                   
                                   if (!searchInput || !resultsContainer) return;
                                   
                                   searchInput.addEventListener('input', (e) => {
                                       const query = e.target.value;
                                       const results = search(query);
                                       
                                       if (!query || query.length < 2) {
                                           resultsContainer.innerHTML = '';
                                           return;
                                       }
                                       
                                       if (results.length === 0) {
                                           resultsContainer.innerHTML = '<div style="padding: 8px; color: #666; font-size: 13px;">No results found</div>';
                                           return;
                                       }
                                       
                                       resultsContainer.innerHTML = results
                                           .map(result => {
                                               const url = result.url;
                                               const title = escapeHtml(result.title);
                                               const type = escapeHtml(result.type);
                                               const project = escapeHtml(result.project);
                                               const preview = escapeHtml(result.content.substring(0, 100));
                                               return `<div class="result-item" onclick="window.location='${url}'" title="${preview}"><strong>${title}</strong><div style="font-size: 12px; color: #666;">${type} • ${project}</div></div>`;
                                           })
                                           .join('');
                                   });
                                   
                                   // Закрываем результаты при клике вне поля
                                   document.addEventListener('click', (e) => {
                                       if (!e.target.closest('.sidebar-search')) {
                                           resultsContainer.innerHTML = '';
                                       }
                                   });
                               }

                               function escapeHtml(text) {
                                   const map = {
                                       '&': '&amp;',
                                       '<': '&lt;',
                                       '>': '&gt;',
                                       '"': '&quot;',
                                       "'": '&#039;'
                                   };
                                   return text.replace(/[&<>"']/g, m => map[m]);
                               }

                               // Инициализация
                               loadSearchIndex();
                               window.initializeSearch = initializeSearch;
                               """;

            await File.WriteAllTextAsync(outputPath, searchScript);
            _logger.Info($"✓ Search script generated at {outputPath}");
        }

        /// <summary>
        /// Очищает Markdown синтаксис из текста
        /// </summary>
        /// <param name="markdown">Маркдаун текст</param>
        /// <returns>Очищенный текст без Markdown</returns>
        private string StripMarkdown(string markdown)
        {
            if (string.IsNullOrEmpty(markdown))
                return "";

            var text = markdown;

            // Убираем YAML frontmatter
            text = Regex.Replace(text, @"^---\s*[\s\S]*?---\s*", "", RegexOptions.Multiline);

            // Убираем code blocks
            text = Regex.Replace(text, @"```[\s\S]*?```", " ");

            // Убираем inline code
            text = Regex.Replace(text, @"`[^`]+`", " ");

            // Убираем заголовки
            text = Regex.Replace(text, @"^#+\s+", "", RegexOptions.Multiline);

            // Убираем ссылки [text](url)
            text = Regex.Replace(text, @"\[([^\]]+)\]\([^\)]+\)", "$1");

            // Убираем bold/italic
            text = Regex.Replace(text, @"[*_]{1,2}([^*_]+)[*_]{1,2}", "$1");

            // Убираем HTML теги
            text = Regex.Replace(text, @"<[^>]+>", " ");

            // Убираем лишние пробелы
            text = Regex.Replace(text, @"\s+", " ");

            return text.Trim();
        }

        /// <summary>
        /// Обрезает текст до максимальной длины
        /// </summary>
        /// <param name="content">Оригинальные стоки текста</param>
        /// <param name="maxLength">Максимальная длина результирующего текста</param>
        /// <returns>Обрезанный текст</returns>
        private string TrimContent(string content, int maxLength)
        {
            if (content.Length <= maxLength)
                return content;

            return content.Substring(0, maxLength) + "...";
        }

        /// <summary>
        /// От Namespace именджер типов и структуры
        /// </summary>
        /// <param name="ns">Намеспейс</param>
        /// <returns>Очищенные namespace</returns>
        private string SanitizeNamespace(string ns)
        {
            return ns.Replace('.', '-').ToLower();
        }

        /// <summary>
        /// Оставляет файл для безопасности
        /// </summary>
        /// <param name="name">Оригинальное имя</param>
        /// <returns>Осыюпненное имя</returns>
        private string SanitizeItemName(string name)
        {
            return name.Replace('<', '_')
                .Replace('>', '_')
                .Replace('.', '_')
                .Replace(' ', '-')
                .ToLower();
        }
    }
}
