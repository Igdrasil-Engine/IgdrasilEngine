namespace IgdrasilEngine.Engine.Utils.Trees
{
    /// <summary>
    /// Расширения для работы с деревьями
    /// </summary>
    public static class TreeExtensions
    {
        /// <summary>
        /// Преобразует коллекцию пар ключ-значение в дерево
        /// </summary>
        /// <typeparam name="TKey">Тип ключа узла дерева</typeparam>
        /// <typeparam name="TValue">Тип значения узла дерева</typeparam>
        /// <param name="pairs">Коллекция пар ключ-значение</param>
        /// <param name="pathSplitter">Функция для разбиения ключа на путь</param>
        /// <param name="pathCombiner">Функция для объединения пути в ключ</param>
        /// <returns>Дерево, построенное из коллекции пар ключ-значение</returns>
        public static Tree<TKey, TValue> ToTree<TKey, TValue>(
            this IEnumerable<KeyValuePair<TKey, TValue>> pairs,
            Func<TKey, IEnumerable<TKey>> pathSplitter,
            Func<IEnumerable<TKey>, TKey> pathCombiner
        ) where TKey : notnull
        {
            var tree = new Tree<TKey, TValue>(pathSplitter, pathCombiner);
            foreach (var (key, value) in pairs) 
                tree.Add(key, value);
            return tree;
        }
    
    }
}