namespace IgdrasilEngine.Engine.Utils.Trees;

public interface IReadOnlyTree<TKey, TValue> : IDictionary<TKey, TValue> where TKey : notnull
{
    public TValue? Value { get; }
    public TreeNodeType NodeType { get; }
    public IReadOnlyTree<TKey, TValue>? Parent { get; }
    public bool ContainsBranch(TKey folder);
    public IReadOnlyTree<TKey, TValue> GetBranch(TKey folder);
    public bool TryGetBranch(TKey folder, out IReadOnlyTree<TKey, TValue>? branch);
    public IEnumerable<TKey> Branches { get; }
    public TKey? GetPath();
}