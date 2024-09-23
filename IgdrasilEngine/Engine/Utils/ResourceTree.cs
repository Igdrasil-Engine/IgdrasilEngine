using System.Collections;

namespace IgdrasilEngine.Engine.Utils;

public class ResourceTree : IEnumerable<KeyValuePair<string, ResourceTree>>
{
    public object? Value { get; private set; }
    private readonly Dictionary<string, ResourceTree> _branches = new();
    public object? this[string path]
    {
        get
        {
            var pos = path.Replace('\\', '/').IndexOf('/');
            if (pos < 0) return Value;
                
            var key = path[..pos];
            if (!_branches.TryGetValue(key, out var branch))
                throw new ArgumentOutOfRangeException($"Branch {key} not exisits!");
            return branch[path[(pos + 1)..]];
        }
    }
    public IEnumerable<string> Keys => _branches.Keys;

    public void Add(string path, object value)
    {
        var pos = path.IndexOf('.');
        if (pos < 0)
        {
            if (!_branches.ContainsKey(path))
                _branches.Add(path, new ResourceTree());
            _branches[path].Value = value;
        }
        else
        {
            var key = path[..pos];
            if (!_branches.ContainsKey(key))
                _branches.Add(key, new ResourceTree());
            _branches[key].Add(path[(pos + 1)..], value);
        }
    }
    public void Remove(string path)
    {
        var pos = path.IndexOf('.');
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

    public IEnumerator<KeyValuePair<string, ResourceTree>> GetEnumerator()
    {
        return _branches.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}