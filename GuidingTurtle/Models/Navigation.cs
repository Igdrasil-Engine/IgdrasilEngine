namespace GuidingTurtle.Models;

/// <summary>
/// Навигационное дерево документации
/// </summary>
public class Navigation
{
    /// <summary>
    /// Корневой узел навигации
    /// </summary>
    public NavigationNode Root { get; set; } = new()
    {
        Title = "Documentation",
        Type = NavigationNodeType.Root,
        Children = []
    };
}