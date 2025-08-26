namespace IgdrasilEngine.Engine.Utils.Trees;

public static class TreeExtensions
{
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