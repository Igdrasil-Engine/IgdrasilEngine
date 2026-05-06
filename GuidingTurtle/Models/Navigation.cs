namespace GuidingTurtle.Models
{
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

        /// <summary>
        /// Идентификатор текущей страницы
        /// </summary>
        public string CurrentPageId { get; set; } = string.Empty; // TODO: Fix this
    }
}