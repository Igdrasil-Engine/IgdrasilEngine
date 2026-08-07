namespace IgdrasilEngine.Engine.Utils.Trees
{
    /// <summary>
    /// Представляет интерфейс для чтения дерева с возможностью доступа к узлам по ключам.
    /// </summary>
    /// <typeparam name="TKey">Тип ключа узла дерева</typeparam>
    /// <typeparam name="TValue">Тип значения узла дерева</typeparam>
    public interface IReadOnlyTree<TKey, TValue> : IDictionary<TKey, TValue> where TKey : notnull
    {
        /// <summary>
        /// Значение узла дерева
        /// </summary>
        public TValue? Value { get; }
        /// <summary>
        /// Тип узла дерева
        /// </summary>
        public TreeNodeType NodeType { get; }
        /// <summary>
        /// Родительский узел дерева
        /// </summary>
        public IReadOnlyTree<TKey, TValue>? Parent { get; }
        /// <summary>
        /// Проверяет, содержит ли дерево ветвь с указанным ключом.
        /// </summary>
        /// <param name="folder">Ключ ветви дерева</param>
        /// <returns>True, если ветвь с указанным ключом существует, иначе False</returns>
        public bool ContainsBranch(TKey folder);
        /// <summary>
        /// Получает ветвь дерева по указанному ключу.
        /// </summary>
        /// <param name="folder">Ключ ветви дерева</param>
        /// <returns>Ветвь дерева с указанным ключом</returns>
        public IReadOnlyTree<TKey, TValue> GetBranch(TKey folder);
        /// <summary>
        /// Пытается получить ветвь дерева по указанному ключу.
        /// </summary>
        /// <param name="folder">Ключ ветви дерева</param>
        /// <param name="branch">Ветвь дерева с указанным ключом, если она существует</param>
        /// <returns>True, если ветвь с указанным ключом существует, иначе False</returns>
        public bool TryGetBranch(TKey folder, out IReadOnlyTree<TKey, TValue>? branch);
        /// <summary>
        /// Перечисляет все ключи ветвей дерева.
        /// </summary>
        public IEnumerable<TKey> Branches { get; }
        /// <summary>
        /// Получает путь к текущему узлу дерева.
        /// </summary>
        /// <returns>Путь к текущему узлу дерева</returns>
        public TKey? GetPath();
    }
}