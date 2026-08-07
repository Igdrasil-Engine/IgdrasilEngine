namespace GuidingTurtle.Models
{
    /// <summary>
    /// Узел навигации
    /// </summary>
    public class NavigationNode
    {
        /// <summary>
        /// Имя дерева контента, к которому принадлежит узел
        /// </summary>
        public string ContentTreeName { get; set; } = string.Empty;
        /// <summary>
        /// Уникальный идентификатор узла
        /// </summary>
        public string Id { get; set; } = Guid.NewGuid().ToString();
        /// <summary>
        /// Заголовок узла навигации
        /// </summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>
        /// Ссылка на страницу (опционально)
        /// </summary>
        public string? Href { get; set; }
        /// <summary>
        /// Иконка узла (опционально)
        /// </summary>
        public string? Icon { get; set; }
        /// <summary>
        /// Тип узла навигации
        /// </summary>
        public NavigationNodeType Type { get; set; }
        /// <summary>
        /// Дочерние узлы навигации
        /// </summary>
        public List<NavigationNode> Children { get; set; } = [];
        /// <summary>
        /// Порядок сортировки узла
        /// </summary>
        public int Order { get; set; }
    }
}