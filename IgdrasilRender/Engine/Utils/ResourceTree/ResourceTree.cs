using System.Collections;

namespace IgdrasilEngine.Engine.Utils.ResourceTree;

public class ResourceTree<T> : IReadOnlyResourceTree<T> where T : class
{
    public T? Value { get; private set; }
    public IReadOnlyResourceTree<T>? Parent { get; }
    private readonly Dictionary<string, ResourceTree<T>> _branches = new();

    public ResourceTree() : this(null) { }
    private ResourceTree(IReadOnlyResourceTree<T>? parent)
    {
        Parent = parent;
    }

    public T? this[string path]
    {
        get
        {
            var pos = path.Replace('\\', '/').IndexOf('/');
            if (pos < 0)
            {
                if (!_branches.TryGetValue(path, out var branch))
                    throw new ArgumentOutOfRangeException($"Branch {path} not exisits!");
                return branch.Value;
            }
            else
            {
                var key = path[..pos];
                if (!_branches.TryGetValue(key, out var branch))
                    throw new ArgumentOutOfRangeException($"Branch {key} not exisits!");
                return branch[path[(pos + 1)..]];
            }
        }
        set => Add(path, value);
    }

    public bool ContainsValue(string path)
    {
        var pos = path.Replace('\\', '/').IndexOf('/');
        if (pos < 0)
            return _branches.TryGetValue(path, out var branch) 
                   && branch.Value != null;
        else
            return _branches.TryGetValue(path[..pos], out var branch)
                   && branch.ContainsValue(path[(pos + 1)..]);
        
    }
    
    public IReadOnlyResourceTree<T> GetBranch(string folder) => _branches[folder];

    public ResourceTree<T> AddBranch(string folder) => _branches[folder] = new ResourceTree<T>();

    public bool TryGetBranch(string folder, out IReadOnlyResourceTree<T>? branch)
    {
        var value = _branches.TryGetValue(folder, out var tree);
        branch = tree;
        return value;
    }

    public bool TryGetValue(string path, out T? value)
    {
        var pos = path.Replace('\\', '/').IndexOf('/');
        if (pos < 0)
        {
            if (_branches.TryGetValue(path, out var branch))
            {
                value = branch.Value;
                return value != null;
            }
        }
        else
        {
            var key = path[..pos];
            if (_branches.TryGetValue(key, out var branch))
                return branch.TryGetValue(path[(pos + 1)..], out value);
        }
        value = null;
        return false;
    }
    public IEnumerable<string> Branches => _branches.Keys;

    public string GetPath()
    {
        if (Parent == null) return "";
        var parentPath = Parent.GetPath();
        if (parentPath == null) return Parent.Branches.First(path => Parent.GetBranch(path) == this);
        return $"{parentPath}/{Parent.Branches.First(path => Parent.GetBranch(path) == this)}";
    }

    public void Add(string path, T? value)
    {
        var pos = path.Replace('\\', '/').IndexOf('/');
        if (pos < 0)
        {
            if (!_branches.ContainsKey(path))
                _branches.Add(path, new ResourceTree<T>(this));
            _branches[path].Value = value;
        }
        else
        {
            var key = path[..pos];
            if (!_branches.ContainsKey(key))
                _branches.Add(key, new ResourceTree<T>(this));
            _branches[key].Add(path[(pos + 1)..], value);
        }
    }
    public void Remove(string path)
    {
        var pos = path.Replace('\\', '/').IndexOf('/');
        if (pos < 0)
        {
            _branches[path].Value = null;
            if (_branches[path].Value == null && _branches[path]._branches.Count == 0)
                _branches.Remove(path);
        }
        else
        {
            var key = path[..pos];
            _branches[key].Remove(path[(pos + 1)..]);
            if (_branches[key].Value == null && _branches[key]._branches.Count == 0)
                _branches.Remove(key);
        }
    }

    private void Remove(Predicate<string> condition, string path)
    {
        if (condition.Invoke(path)) Value = null;
        foreach (var (key, value) in _branches)
            value.Remove(condition, path + "/" + key);
    }
    public void Remove(Predicate<string> condition)
    {
        if (condition.Invoke("")) Value = null;
        foreach (var (key, value) in _branches)
            value.Remove(condition, key);
    }

    private IEnumerable<KeyValuePair<string, T>> GetEnumerator(string path)
    {
        var selectMany = _branches.SelectMany(pair => pair.Value.GetEnumerator(path + "/" + pair.Key));
        if (Value != null) selectMany = selectMany.Append(new KeyValuePair<string, T>(path, Value));
        return selectMany;
    }
    
    public IEnumerator<KeyValuePair<string, T>> GetEnumerator()
    {
        var selectMany = _branches.SelectMany(pair => pair.Value.GetEnumerator(pair.Key));
        if (Value != null) selectMany = selectMany.Append(new KeyValuePair<string, T>("", Value));
        return selectMany.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void Clear()
    {
        Value = null;
        _branches.Clear();
    }
}