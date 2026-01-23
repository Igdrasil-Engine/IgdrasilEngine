using System.Text;
using GuidingTurtle.Configuration;
using GuidingTurtle.Models;
using GuidingTurtle.Utils;

namespace GuidingTurtle.Services;

/// <summary>
/// Сервис для загрузки Markdown файлов и построения дерева контента
/// </summary>
public class MarkdownLoader(GeneratorConfig config)
{

    /// <summary>
    /// Загружает дерево Markdown файлов из указанного пути
    /// </summary>
    /// <param name="path">Путь к директории или файлу Markdown</param>
    /// <returns>Дерево Markdown файлов</returns>
    /// <exception cref="DirectoryNotFoundException">Если указанный путь не существует</exception>
    public ContentTree Load(string path)
    {
        // Check that is directory
        if (!Directory.Exists(path))
        {
            // Check that is file
            if (File.Exists(path) && Path.GetExtension(path).Equals(".md", StringComparison.OrdinalIgnoreCase))
            {
                return BuildTree(
                    File.ReadAllText(path), 
                    Path.GetFileNameWithoutExtension(path), 
                    []
                );
            }
            // Otherwise throw
            throw new DirectoryNotFoundException($"Directory not found: {path}");
        }
        // Load directory index page
        string? content = null;
        foreach (var index in config.IndexPageNames)
        {
            var indexPath = Path.Combine(path, index);
            if (!File.Exists(indexPath)) continue;
            content ??= File.ReadAllText(indexPath);
            break;
        }
        var name = Path.GetFileName(path);
        var children = LoadChildren(path); 

        // Добавляем автоматически сгенерированную страницу со списком содержимого если нет индексной страницы
        content ??= GenerateContentPage(name, children);
        
        return BuildTree(
            content,
            name, 
            children
        );
    }

    private string GenerateContentPage(string name, Dictionary<string, ContentTree> children)
    {
        string content;
        var sb = new StringBuilder();
        sb.AppendLine($"# {name}");
        sb.AppendLine();
        sb.AppendLine("## Содержание");
        foreach (var child in children.Keys.OrderBy(x => x))
            sb.AppendLine($"- [{child}]({child}/)");
        content = PageTemplatePresets.GenerateDocPage(
            config.DefaultTemplateName,
            name,
            sb.ToString()
        );
        return content;
    }

    private ContentTree BuildTree(string? content, string name, Dictionary<string, ContentTree> children)
    {
        var contentNonNull = content ?? string.Empty;
        var dataPre = YamlHelper.ExtractAndLoadFromText(ref contentNonNull, false);
        var order = 0;
        if (dataPre.TryGetValue("order", out var orderObjPre)) {
            if (orderObjPre is int orderPre) {
                order = orderPre;
            } else if (orderObjPre is string orderStr && int.TryParse(orderStr, out var orderParsed)) {
                order = orderParsed;
            }
        }

        // Если страница помечена как приватная, подменяем её содержимое на пустое или генерируемое
        if (!config.IncludePrivateDocs && dataPre.TryGetValue("private", out var privateObj)) {
            if (privateObj is bool isPrivate && isPrivate) {
                content = children.Count > 0 ? GenerateContentPage(name, children) : null;
            } else if (privateObj is string privateStr && bool.TryParse(privateStr, out var isPrivateStr) && isPrivateStr) {
                content = children.Count > 0 ? GenerateContentPage(name, children) : null;
            }
        }
        return new ContentTree // Load single markdown file
        {
            Content = content,
            Order = order,
            Children = children,
            Name = name
        };
    }

    /// <summary>
    /// Рекурсивно загружает дочерние элементы MarkdownTree из директории
    /// </summary>
    /// <param name="path">Путь к директории</param>
    /// <returns>Словарь дочерних элементов MarkdownTree</returns>
    private Dictionary<string, ContentTree> LoadChildren(string path)
    {
        var children = new Dictionary<string, ContentTree>();
        var entries = Directory.GetFileSystemEntries(path);
        foreach (var entry in entries)
        {
            var name = Path.GetFileNameWithoutExtension(entry);
            if (config.IndexPageNames.Contains($"{name}.md", StringComparer.OrdinalIgnoreCase))
                continue; // Skip index files
            children[name] = Load(entry);
        }
        return children;
    }
}