using System.Collections;

namespace IgdrasilEngine.Engine.IO;

public static class PropertiesUtils
{
    public static string Serialize(PropertyTree value)
    {
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, leaveOpen: true))
            value.Write(writer, "");
        stream.Position = 0;

        using (var reader = new StreamReader(stream))
            return reader.ReadToEnd();
    }
    public static PropertyTree Deserialize(string value)
    {
        var tree = new PropertyTree();
        using var stream = new MemoryStream();
        
        using (var writer = new StreamWriter(stream, leaveOpen: true))
            writer.Write(value);
        
        using (var reader = new StreamReader(stream))
        {
            do {
                var line = reader.ReadLine();
                if (line == null) break;
                var strings = line.Split('=');
                if (strings.Length != 2)
                    throw new IOException("Property parsing error!");
                tree.Add(strings[0], strings[1]);
            } while (true);
        }

        return tree;
    }
    
    
    public class PropertyTree : IEnumerable<KeyValuePair<string, PropertyTree>>
    {
        public string? Value { get; private set; }
        private readonly Dictionary<string, PropertyTree> _branches = new();
        public PropertyTree this[string path]
        {
            get
            {
                var pos = path.IndexOf('.');
                if (pos < 0) return _branches[path];
                
                var key = path[..pos];
                if (!_branches.TryGetValue(key, out var branch))
                    throw new ArgumentOutOfRangeException($"Branch {key} not exisits!");
                return branch[path[(pos + 1)..]];
            }
        }

        public IEnumerable<string> Keys => _branches.Keys;
        
        public void AddBranch(string key, PropertyTree branch) => _branches[key] = branch;

        public void Add(string path, string value)
        {
            var pos = path.IndexOf('.');
            if (pos < 0)
            {
                if (!_branches.ContainsKey(path))
                    _branches.Add(path, new PropertyTree());
                _branches[path].Value = value;
            }
            else
            {
                var key = path[..pos];
                if (!_branches.ContainsKey(key))
                    _branches.Add(key, new PropertyTree());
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

        public void Write(TextWriter writer, string path)
        {
            if (Value != null)
            {
                writer.Write(path);
                writer.Write("=");
                writer.WriteLine(Value);
            }

            foreach (var (key, subTree) in _branches)
                subTree.Write(writer, $"{path}.{key}");
        }

        public IEnumerator<KeyValuePair<string, PropertyTree>> GetEnumerator()
        {
            return _branches.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}