using Scriban;
using Scriban.Parsing;
using Scriban.Runtime;

namespace GuidingTurtle.Services
{
    /// <summary>
    /// Пользовательский загрузчик шаблонов Scriban из указанной директории
    /// </summary>
    public class CustomTemplateLoader : ITemplateLoader
    {
        private readonly string _templateDirectory;

        /// <summary>
        /// Пользовательский загрузчик шаблонов Scriban из указанной директории
        /// </summary>
        public CustomTemplateLoader(string templateDirectory)
        {
            _templateDirectory = templateDirectory;
        }

        /// <summary>
        /// Возвращает полный путь к шаблону
        /// </summary>
        public string GetPath(TemplateContext context, SourceSpan callerSpan, string templateName) => 
            Path.Combine(_templateDirectory, templateName);

        /// <summary>
        /// Синхронно загружает содержимое шаблона
        /// </summary>
        public string Load(TemplateContext context, SourceSpan callerSpan, string templatePath) => 
            File.Exists(templatePath) 
                ? File.ReadAllText(templatePath) 
                : throw new FileNotFoundException($"Included template not found: {templatePath}");

        /// <summary>
        /// Асинхронно загружает содержимое шаблона
        /// </summary>
        public async ValueTask<string> LoadAsync(TemplateContext context, SourceSpan callerSpan, string templatePath) => 
            File.Exists(templatePath) 
                ? await File.ReadAllTextAsync(templatePath) 
                : throw new FileNotFoundException($"Included template not found: {templatePath}");
    }
}