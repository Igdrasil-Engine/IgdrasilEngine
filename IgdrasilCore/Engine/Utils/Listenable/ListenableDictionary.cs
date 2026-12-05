using System.Collections;

namespace IgdrasilEngine.Engine.Utils.Listenable;

public class ListenableDictionary<TKey, TValue>(IDictionary<TKey, TValue> dictionary)
    : IDictionary<TKey, TValue>, IDictionary, IReadOnlyDictionary<TKey, TValue>
    where TKey : notnull
{
    public ListenableDictionary() : this(new Dictionary<TKey, TValue>())
    {
    }

    private event Action<KeyValuePair<TKey, TValue>>? OnChanged;
    private event Action? OnChangedNoValue;

    public TValue this[TKey key]
    {
        get => dictionary[key];
        set
        {
            dictionary[key] = value;
            NotifyChanged(new KeyValuePair<TKey, TValue>(key, value));
        }
    }

    object? IDictionary.this[object key]
    {
        get => key is TKey typedKey ? dictionary[typedKey] : null;
        set
        {
            var typedKey = ConvertKey(key);
            this[typedKey] = ConvertValue(value);
        }
    }

    public ICollection<TKey> Keys => dictionary.Keys;
    public ICollection<TValue> Values => dictionary.Values;
    IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => dictionary.Keys;
    IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => dictionary.Values;
    public int Count => dictionary.Count;
    public bool IsReadOnly => dictionary.IsReadOnly;

    public bool IsFixedSize => dictionary is IDictionary nonGenericDictionary && nonGenericDictionary.IsFixedSize;
    public bool IsSynchronized => (dictionary as ICollection)?.IsSynchronized ?? false;
    public object SyncRoot => (dictionary as ICollection)?.SyncRoot ?? this;

    ICollection IDictionary.Keys => dictionary.Keys.ToArray();
    ICollection IDictionary.Values => dictionary.Values.ToArray();

    public void Add(TKey key, TValue value)
    {
        dictionary.Add(key, value);
        NotifyChanged(new KeyValuePair<TKey, TValue>(key, value));
    }

    public void Add(KeyValuePair<TKey, TValue> item) => Add(item.Key, item.Value);

    void IDictionary.Add(object key, object? value) => Add(ConvertKey(key), ConvertValue(value));

    public void Clear()
    {
        if (Count == 0)
            return;

        foreach (var pair in dictionary.ToArray())
            NotifyChanged(pair);

        dictionary.Clear();
    }

    public bool Contains(KeyValuePair<TKey, TValue> item) => dictionary.Contains(item);
    public bool ContainsKey(TKey key) => dictionary.ContainsKey(key);
    public bool Contains(object key) => key is TKey typedKey && dictionary.ContainsKey(typedKey);

    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) => dictionary.CopyTo(array, arrayIndex);

    public void CopyTo(Array array, int index)
    {
        foreach (var pair in dictionary)
            array.SetValue(new DictionaryEntry(pair.Key!, pair.Value), index++);
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() => dictionary.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    IDictionaryEnumerator IDictionary.GetEnumerator() =>
        new Hashtable(dictionary.ToDictionary(pair => (object)pair.Key, pair => pair.Value)).GetEnumerator();

    public bool Remove(TKey key)
    {
        if (!dictionary.TryGetValue(key, out var value))
            return false;

        var removed = dictionary.Remove(key);
        if (removed)
            NotifyChanged(new KeyValuePair<TKey, TValue>(key, value));

        return removed;
    }

    public bool Remove(KeyValuePair<TKey, TValue> item)
    {
        var removed = dictionary.Remove(item);
        if (removed)
            NotifyChanged(item);

        return removed;
    }

    void IDictionary.Remove(object key)
    {
        if (key is TKey typedKey)
            Remove(typedKey);
    }

    public bool TryGetValue(TKey key, out TValue value) => dictionary.TryGetValue(key, out value!);

    public void AddOnChangedListener(Action listener) => OnChangedNoValue += listener;
    public void RemoveOnChangedListener(Action listener) => OnChangedNoValue -= listener;
    public void AddOnChangedListener(Action<KeyValuePair<TKey, TValue>> listener) => OnChanged += listener;
    public void RemoveOnChangedListener(Action<KeyValuePair<TKey, TValue>> listener) => OnChanged -= listener;

    private void NotifyChanged(KeyValuePair<TKey, TValue> pair)
    {
        OnChanged?.Invoke(pair);
        OnChangedNoValue?.Invoke();
    }

    private static TKey ConvertKey(object key)
    {
        if (key is TKey typedKey)
            return typedKey;

        throw new ArgumentException($"Key must be of type {typeof(TKey)}.", nameof(key));
    }

    private static TValue ConvertValue(object? value)
    {
        if (value is TValue typedValue)
            return typedValue;

        if (value is null && default(TValue) is null)
            return default!;

        throw new ArgumentException($"Value must be of type {typeof(TValue)}.", nameof(value));
    }
}
