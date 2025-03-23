namespace IgdrasilEngine.Engine.Utils.ResourceTree;

public interface IReadOnlyResourceTree<T> : IEnumerable<KeyValuePair<string, T>>
{
    public T? Value { get; }
    public IReadOnlyResourceTree<T>? Parent { get; }
    public T? this[string path] { get; }
    public bool TryGetValue(string path, out T? value);
    public bool ContainsValue(string path);
    public IReadOnlyResourceTree<T> GetBranch(string folder);
    public bool TryGetBranch(string folder, out IReadOnlyResourceTree<T>? branch);
    public IEnumerable<string> Branches { get; }
    public string? GetPath();
}