using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace IgdrasilEngine.Engine.Utils.Structures;

public abstract class ChunkedDictionary<TKey, TGlobalKey, TLocalKey, TValue> : IDictionary<TKey, TValue> 
    where TKey : notnull 
    where TLocalKey : notnull 
    where TGlobalKey : notnull
{
    private readonly Dictionary<TGlobalKey, Dictionary<TLocalKey, TValue>> _chunks = new();

    protected abstract TKey Merge(TGlobalKey global, TLocalKey local);
    protected abstract (TGlobalKey global, TLocalKey local) Split(TKey key);
    
    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        lock (this)
        {
            return _chunks.SelectMany(chunk =>
                chunk.Value.Select(local =>
                    new KeyValuePair<TKey, TValue>(
                        Merge(chunk.Key, local.Key),
                        local.Value
                    )
                )
            ).GetEnumerator();
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
    {
        lock (this)
        {
            var (global, local) = Split(item.Key);
            if (!_chunks.ContainsKey(global))
                _chunks.Add(global, new Dictionary<TLocalKey, TValue>());
            _chunks[global].Add(local, item.Value);
        }
    }

    public void Clear()
    {
        lock (this)
        {
            foreach (var chunk in _chunks.Values) chunk.Clear();
            _chunks.Clear();
        }
    }

    bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
    {
        lock (this)
        {
            var (global, local) = Split(item.Key);
            return _chunks.ContainsKey(global)
                   && _chunks[global].Contains(new KeyValuePair<TLocalKey, TValue>(local, item.Value));
        }
    }

    void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
    {
        lock (this)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            if ((uint)index > (uint)array.Length)
                throw new ArgumentOutOfRangeException(nameof(index), "Index of array was out of range!");

            if (array.Length - index < Count)
                throw new ArgumentException("Array too small!");

            foreach (var (global, chunk) in _chunks)
            foreach (var (local, value) in chunk)
                array[index++] = new KeyValuePair<TKey, TValue>(Merge(global, local), value);
        }
    }

    bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item) => Remove(item.Key);

    public int Count
    {
        get {
            lock (this)
            {
                return _chunks.Sum(chunk => chunk.Value.Count);
            }
        }
    }

    public bool IsReadOnly => false;

    public void Add(TKey key, TValue value)
    {
        lock (this)
        {
            var (global, local) = Split(key);
            if (!_chunks.ContainsKey(global))
                _chunks.Add(global, new Dictionary<TLocalKey, TValue>());
            _chunks[global].Add(local, value);
        }
    }

    public bool ContainsKey(TKey key)
    {
        lock (this)
        {
            var (global, local) = Split(key);
            return _chunks.ContainsKey(global) && _chunks[global].ContainsKey(local);
        }
    }

    public bool Remove(TKey key)
    {
        lock (this)
        {
            var (global, local) = Split(key);
            if (!_chunks.TryGetValue(global, out var chunk)) return false;
            if (!chunk.Remove(local)) return false;
            if (chunk.Count == 0) _chunks.Remove(global);
            return true;
        }
    }

    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        lock (this)
        {
            var (global, local) = Split(key);
            value = default;
            return _chunks.TryGetValue(global, out var chunk)
                   && chunk.TryGetValue(local, out value);
        }
    }

    public TValue this[TKey key]
    {
        get
        {
            lock (this)
            {
                var (global, local) = Split(key);
                return _chunks[global][local];
            }
        }
        set
        {
            lock (this)
            {
                var (global, local) = Split(key);
                if (!_chunks.ContainsKey(global))
                    _chunks.Add(global, new Dictionary<TLocalKey, TValue>());
                _chunks[global][local] = value;
            }
        }
    }

    public ICollection<TKey> Keys
    {
        get
        {
            lock (this)
            {
                return _chunks.SelectMany(
                    chunk => chunk.Value.Select(
                        local => Merge(chunk.Key, local.Key)
                    )
                ).ToHashSet();
            }
        }
    }

    public ICollection<TValue> Values
    {
        get
        {
            lock (this)
            {
                return _chunks.SelectMany(
                    chunk => chunk.Value.Select(
                        local => local.Value
                    )
                ).ToHashSet();
            }
        }
    }

    public Dictionary<TLocalKey, TValue> GetChunk(TGlobalKey key) => _chunks[key];

    public TValue GetValueOrDefault(TKey key, TValue defaultValue = default) => 
        TryGetValue(key, out var value) ? value : defaultValue;
}