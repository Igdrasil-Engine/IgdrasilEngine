
namespace GuidingTurtle.Models;

/// <summary>
/// Дерево контента для хранения иерархической структуры файлов и контента
/// </summary>
public class ContentTree
{
    /// <summary>
    /// Имя узла в дереве контента
    /// </summary>
    public string? Name { get; set; }
    
    /// <summary>
    /// Порядок узла для сортировки
    /// </summary>
    public int Order { get; set; } = 0;
    /// <summary>
    /// Текстовое содержимое узла
    /// </summary>
    public string? Content { get; set; }
    /// <summary>
    /// Дочерние узлы дерева
    /// </summary>
    public IDictionary<string, ContentTree> Children { get; set; } = new Dictionary<string, ContentTree>();
}