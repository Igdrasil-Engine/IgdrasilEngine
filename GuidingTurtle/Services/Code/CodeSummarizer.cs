using System.Text;
using GuidingTurtle.Configuration;
using GuidingTurtle.Models;
using GuidingTurtle.Models.Code;

namespace GuidingTurtle.Services.Code;

public class CodeSummarizer(ApiConfig apiConfig)
{
    /// <summary>
    /// Проверяет, включено ли извлечение API в конфигурации
    /// </summary>
    public bool IsEnabled => apiConfig.EnableApiExtraction;


    /// <summary>
    /// Создаёт сводку для всех элементов кода, извлечённых экстрактором, сгруппированную по namespace'ам
    /// </summary>
    /// <param name="extractor">Экстрактор кода для извлечения элементов</param>
    /// <returns>Дерево содержимого со сводкой, сгруппированной по namespace'ам</returns>
    public Dictionary<string, ContentTree> SummarizeByNamespace(ICodeExtractor extractor)
    {
        if (!IsEnabled) throw new InvalidOperationException("API extraction is disabled in the configuration.");
        var namespaces = new Dictionary<string, (StringBuilder, Dictionary<string, ContentTree>)>();

        foreach (var item in extractor.ExtractCodeItems())
        {
            var index = item.Namespace.LastIndexOf('.');
            var namespaceName = item.Namespace[(index + 1)..].ToLower();
            if (!namespaces.ContainsKey(item.Namespace))
                namespaces[item.Namespace] = (new StringBuilder(), []);
            SummarizeItem(
                namespaces[item.Namespace].Item1,
                namespaces[item.Namespace].Item2,
                extractor, item
            );
        }
        return namespaces.ToDictionary(
            kvp => kvp.Key,
            kvp =>
            {
                var (contentBuilder, childTrees) = kvp.Value;
                return new ContentTree
                {
                    Content = contentBuilder.ToString(),
                    Children = childTrees
                };
            }
            );
    }
    /// <summary>
    /// Создаёт сводку для всех элементов кода, извлечённых экстрактором
    /// </summary>
    /// <param name="extractor">Экстрактор кода для извлечения элементов</param>
    /// <param name="title">Заголовок страницы API</param>
    /// <returns>Дерево содержимого со сводкой</returns>
    public ContentTree Summarize(ICodeExtractor extractor, string title = "API Summary")
    {
        if (!IsEnabled) return new ContentTree
        {
            Content = "API extraction is disabled in the configuration."
        };
        var sb = new StringBuilder();
        var children = new Dictionary<string, ContentTree>();
        
        foreach (var item in extractor.ExtractCodeItems())
            SummarizeItem(sb, children, extractor, item);
        return new ContentTree
        {
            Content = PageTemplatePresets.GenerateApiPage(
                apiConfig.DocConfig, title, sb.ToString()
            ),
            Children = children
        };
    }
    /// <summary>
    ///  Создаёт сводку для одного элемента кода
    /// </summary>
    /// <param name="content">Строковый строитель для добавления текста сводки</param>
    /// <param name="children">Дочерние элементы сводки</param>
    /// <param name="extractor">Экстрактор кода для извлечения элементов</param>
    /// <param name="item">Элемент кода для создания сводки</param>
    private void SummarizeItem(
        StringBuilder content, Dictionary<string, ContentTree> children,
        ICodeExtractor extractor, CodeItem item)
    {
        if (!apiConfig.IncludeNonPublicMembers && !item.AccessModifiers.Contains("public")) return;
        if (item.NestedExtractor == null)
        {
            content.AppendLine($"#### {item.Signature}");
            TryPrintSummary(content, extractor, item);
            return;
        }
        content.AppendLine($"#### [{item.Signature}](./{item.Name.ToLower()}/)");
        TryPrintSummary(content, extractor, item);
        children[item.Name] = Summarize(item.NestedExtractor, item.Name);
    }

    private static void TryPrintSummary(StringBuilder content, ICodeExtractor extractor, CodeItem item)
    {
        var summary = extractor.TryGetCodeItemSummary(item.Name);
        if (summary == null) {
             summary = extractor.TryGetCodeItemSummary($"{item.Namespace}.{item.Name}");
            if (summary == null) return;
        }
        if (!string.IsNullOrWhiteSpace(summary.Description))
        {
            content.AppendLine(string.Join(
                Environment.NewLine, 
                summary.Description.Replace("///", Environment.NewLine)
                    .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => $"> {s.Trim()}  ")
            ));
            content.AppendLine("> ");
        }
        if (summary.TypeParameters.Count > 0)
        {
            content.AppendLine("> **Type Parameters:**");
            foreach (var param in summary.TypeParameters)
                content.AppendLine($"> - **{param.Key}**: {param.Value}");
            content.AppendLine("> ");
        }
        if (summary.Parameters.Count > 0)
        {
            content.AppendLine("> **Parameters:**");
            foreach (var param in summary.Parameters)
                content.AppendLine($"> - **{param.Key}**: {param.Value}");
            content.AppendLine("> ");
        }
        if (!string.IsNullOrWhiteSpace(summary.Returns))
        {
            content.AppendLine($"> **Returns:** {summary.Returns}");
            content.AppendLine();
        }
    }
}