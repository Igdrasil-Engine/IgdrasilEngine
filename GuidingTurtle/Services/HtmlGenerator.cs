using System.Net;
using GuidingTurtle.Configuration;
using GuidingTurtle.Models;
using GuidingTurtle.Utils;
using IgdrasilLogging.Engine.Logging;
using Markdig;
using Scriban;
using Scriban.Parsing;
using Scriban.Runtime;

namespace GuidingTurtle.Services
{
    /// <summary>
    /// Сервис генерации HTML из Markdown с помощью Scriban шаблонов
    /// </summary>
    public class HtmlGenerator
    {
        /// <summary>
        /// Pipeline Markdig для обработки Markdown в HTML с поддержкой расширений
        /// </summary>
        private readonly MarkdownPipeline _pipeline;

        /// <summary>
        /// Логгер для записи ошибок и информационных сообщений
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Конфигурация генератора с путями к шаблонам и параметрами
        /// </summary>
        private readonly GeneratorConfig _config;

        /// <summary>
        /// Кэш загруженных Scriban шаблонов, ключ - имя шаблона
        /// </summary>
        private readonly Dictionary<string, Template> _templates = [];

        /// <summary>
        /// Параметры парсера Scriban для обработки выражений в шаблонах
        /// </summary>
        private static readonly ParserOptions ParserOptions = new()
        {
            ExpressionDepthLimit = 256
        };

        /// <summary>
        /// Параметры лексера Scriban для обработки синтаксиса шаблонов
        /// </summary>
        private static readonly LexerOptions LexerOptions = new()
        {
            Lang = ScriptLang.Default
        };

        /// <summary>
        /// Инициализирует генератор HTML с загрузкой всех Scriban шаблонов
        /// </summary>
        /// <param name="logger">Логгер для отладки и вывода ошибок</param>
        /// <param name="config">Конфигурация генератора с путями к шаблонам</param>
        public HtmlGenerator(ILogger logger, GeneratorConfig config)
        {
            _pipeline = new MarkdownPipelineBuilder()
                .UseAdvancedExtensions()
                .Build();
            _logger = logger;
            _config = config;
            var files = Directory.GetFiles(config.TemplatePath, "*.sbn*");
            foreach (var file in files)
            {
                var templateName = Path.GetFileNameWithoutExtension(file);
                var templateContent = File.ReadAllText(file);
                var template = Template.Parse(templateContent, file, ParserOptions, LexerOptions);
                if (template.HasErrors)
                {
                    var details = string.Join("; ", template.Messages.Select(m => m.ToString()));
                    _logger.Error($"Failed to load template {templateName}: {details}");
                    continue;
                }
                _templates[templateName] = template;
            }
        }

        /// <summary>
        /// Генерирует обычную страницу (page или api по умолчанию)
        /// </summary>
        public async ValueTask<string> RenderPage(string content, Navigation navigation)
        {
            var config = YamlHelper.ExtractAndLoadFromText(ref content);
            var htmlContent = Markdown.ToHtml(content, _pipeline);
        
            var templateName = ResolveTemplateName(config);
            var globals = BuildGlobals(htmlContent, navigation, config);

            return await RenderWithTemplate(templateName, globals, navigation, content, config);
        }

        /// <summary>
        /// Внутренний метод рендера с обработкой ошибок
        /// </summary>
        private async ValueTask<string> RenderWithTemplate(
            string templateName,
            ScriptObject globals,
            Navigation navigation,
            string content,
            Dictionary<string, object> config)
        {
            var template = TryGetTemplate(templateName);
            if (template is null)
            {
                return await RenderErrorTemplate(navigation, content, config,
                    templateName, $"Template '{templateName}' was not found in '{_config.TemplatePath}'.");
            }

            try
            {
                return await RenderTemplateAsync(template, globals);
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed to render template '{templateName}': {ex.Message}");
                return await RenderErrorTemplate(navigation, content, config,
                    templateName, $"Failed to render template '{templateName}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Пытается получить шаблон по названию или возвращает шаблон ошибки
        /// </summary>
        /// <param name="templateName">Название запрашиваемого шаблона</param>
        /// <returns>Найденный шаблон или null если не найден ни один</returns>
        private Template? TryGetTemplate(string templateName)
        {
            if (_templates.TryGetValue(templateName, out var template))
            {
                return template;
            }

            _logger.Warning($"Template '{templateName}' not found. Requested from '{_config.TemplatePath}'.");
            var errorKey = string.IsNullOrWhiteSpace(_config.ErrorTemplateName) ? "error" : _config.ErrorTemplateName;
            return _templates.TryGetValue(errorKey, out var errorTemplate) ? errorTemplate : null;
        }

        /// <summary>
        /// Разрешает имя шаблона из конфигурации или использует имя по умолчанию
        /// </summary>
        /// <param name="config">Конфигурация frontmatter Markdown файла</param>
        /// <returns>Имя шаблона для использования</returns>
        private string ResolveTemplateName(Dictionary<string, object> config)
        {
            if (config.TryGetValue("layout", out var name) && name is string s && !string.IsNullOrWhiteSpace(s))
            {
                return s;
            }

            return string.IsNullOrWhiteSpace(_config.DefaultTemplateName) ? "page" : _config.DefaultTemplateName;
        }

        /// <summary>
        /// Строит объект глобальных переменных для Scriban контекста
        /// </summary>
        /// <param name="content">HTML содержимое страницы</param>
        /// <param name="url">URL страницы</param>
        /// <param name="navigation">Объект навигации</param>
        /// <param name="config">Конфигурация страницы из frontmatter</param>
        /// <returns>ScriptObject с глобальными переменными</returns>
        private static ScriptObject BuildGlobals(string content, Navigation navigation, Dictionary<string, object> config)
        {
            var obj = new ScriptObject();
            obj["title"] = "Unnamed Page";
            foreach (var (k, v) in config) obj[k] = v;
            obj["navigation"] = navigation;
            obj["content"] = content;
            return obj;
        }

        /// <summary>
        /// Создаёт контекст выполнения Scriban с глобальными переменными
        /// </summary>
        /// <param name="globals">Глобальные переменные для шаблона</param>
        /// <returns>Готовый TemplateContext для рендера</returns>
        private TemplateContext CreateContext(ScriptObject globals)
        {
            var context = new TemplateContext
            {
                TemplateLoader = new CustomTemplateLoader(_config.TemplatePath),
                TemplateLoaderLexerOptions = LexerOptions,
                TemplateLoaderParserOptions = ParserOptions,
                MemberRenamer = member => member.Name.ToLower(),
                StrictVariables = true,
                AutoIndent = false
            };

            context.PushGlobal(globals);
            return context;
        }

        /// <summary>
        /// Асинхронно рендерит шаблон с глобальными переменными
        /// </summary>
        /// <param name="template">Scriban шаблон для рендера</param>
        /// <param name="globals">Глобальные переменные контекста</param>
        /// <returns>Рендеренная HTML строка</returns>
        private async ValueTask<string> RenderTemplateAsync(Template template, ScriptObject globals)
        {
            var context = CreateContext(globals);
            return await template.RenderAsync(context);
        }

        /// <summary>
        /// Рендерит страницу ошибки с информацией об ошибке
        /// </summary>
        /// <param name="navigation">Объект навигации для контекста</param>
        /// <param name="content">Оригинальное содержимое</param>
        /// <param name="config">Конфигурация страницы</param>
        /// <param name="requestedTemplate">Имя шаблона, который не удалось загрузить</param>
        /// <param name="message">Сообщение об ошибке</param>
        /// <param name="exception">Опциональное исключение с подробностями</param>
        /// <returns>HTML страница с информацией об ошибке</returns>
        private async ValueTask<string> RenderErrorTemplate(
            Navigation navigation,
            string content,
            Dictionary<string, object> config,
            string requestedTemplate,
            string message,
            Exception? exception = null)
        {
            _logger.Error(message);

            var globals = BuildGlobals(content, navigation, config);
            globals["error"] = new ScriptObject
            {
                ["message"] = message,
                ["template"] = requestedTemplate,
                ["exception"] = exception?.ToString()
            };

            var errorKey = string.IsNullOrWhiteSpace(_config.ErrorTemplateName) ? "error" : _config.ErrorTemplateName;
            if (_templates.TryGetValue(errorKey, out var errorTemplate))
            {
                try
                {
                    return await RenderTemplateAsync(errorTemplate, globals);
                }
                catch (Exception ex)
                {
                    _logger.Error($"Failed to render error template: {ex.Message}");
                }
            }

            var encoded = WebUtility.HtmlEncode(message);
            return $"<h1>Template error</h1><p>{encoded}</p>";
        }
    }
}