using System.Collections;

namespace IgdrasilEngine.Engine.Utils.Listenable;

public class ListenableList<T>(IList<T> list) : IList<T>, IList, IReadOnlyList<T>, IListenableEnumerable<T>
{
    public ListenableList() : this([])
    {
    }

    private event Action<T>? OnChanged;
    private event Action<T>? OnRemoved;

    private event Action? OnChangedNoValue;

    public T this[int index]
    {
        get => list[index];
        set
        {
            var previous = list[index];
            list[index] = value;
            if (!EqualityComparer<T>.Default.Equals(previous, value)) OnRemoved?.Invoke(previous);
            NotifyChanged(value);
        }
    }

    object? IList.this[int index]
    {
        get => this[index];
        set => this[index] = ConvertItem(value);
    }

    public int Count => list.Count;
    public bool IsReadOnly => list.IsReadOnly;
    public bool IsFixedSize => list is IList nonGenericList && nonGenericList.IsFixedSize;
    public bool IsSynchronized => (list as ICollection)?.IsSynchronized ?? false;
    public object SyncRoot => (list as ICollection)?.SyncRoot ?? this;

    public IEnumerator<T> GetEnumerator() => list.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void Add(T item)
    {
        list.Add(item);
        NotifyChanged(item);
    }

    int IList.Add(object? value)
    {
        Add(ConvertItem(value));
        return Count - 1;
    }

    public void Clear()
    {
        if (Count == 0)
            return;

        var removed = list.ToArray();
        foreach (var t in removed) NotifyChanged(t);
        list.Clear();
        foreach (var t in removed) OnRemoved?.Invoke(t);
    }

    public bool Contains(T item) => list.Contains(item);
    public bool Contains(object? value) => IsCompatibleObject(value) && Contains((T)value!);

    public void CopyTo(T[] array, int arrayIndex) => list.CopyTo(array, arrayIndex);

    public void CopyTo(Array array, int index)
    {
        if (list is ICollection collection)
        {
            collection.CopyTo(array, index);
            return;
        }

        for (var i = 0; i < Count; i++)
            array.SetValue(list[i], index + i);
    }

    public int IndexOf(T item) => list.IndexOf(item);
    public int IndexOf(object? value) => IsCompatibleObject(value) ? IndexOf((T)value!) : -1;

    public void Insert(int index, T item)
    {
        list.Insert(index, item);
        NotifyChanged(item);
    }

    void IList.Insert(int index, object? value) => Insert(index, ConvertItem(value));

    public bool Remove(T item)
    {
        var removed = list.Remove(item);
        if (removed)
        {
            OnRemoved?.Invoke(item);
            NotifyChanged(item);
        }

        return removed;
    }

    void IList.Remove(object? value)
    {
        if (!IsCompatibleObject(value))
            return;

        Remove((T)value!);
    }

    public void RemoveAt(int index)
    {
        var removed = list[index];
        NotifyChanged(removed);
        list.RemoveAt(index);
        OnRemoved?.Invoke(removed);
    }

    // This method removes all items which matches the predicate.
    // The complexity is O(n).
    public int RemoveAll(Predicate<T> match)
    {
        var count = 0;
        for (var i = 0; i < list.Count; i++)
        {
            if (!match(list[i])) continue;
            var removed = list[i];
            NotifyChanged(removed);
            list.RemoveAt(i);
            OnRemoved?.Invoke(removed);
            i--;
            count++;
        }
        return count;
    }

    public void ForEach(Action<T> action)
    {
        foreach (var item in list)
            action(item);
    }

    public void AddOnChangedListener(Action listener) => OnChangedNoValue += listener;
    public void RemoveOnChangedListener(Action listener) => OnChangedNoValue -= listener;

    public void AddOnChangedListener(Action<T> listener) => OnChanged += listener;
    public void RemoveOnChangedListener(Action<T> listener) => OnChanged -= listener;

    /// <summary>Subscribes to removals after the backing list has changed, including replacement and clear.</summary>
    /// <param name="listener">Removed-value callback.</param>
    public void AddOnRemovedListener(Action<T> listener) => OnRemoved += listener;
    /// <summary>Unsubscribes a removed-value callback.</summary>
    /// <param name="listener">Previously registered callback.</param>
    public void RemoveOnRemovedListener(Action<T> listener) => OnRemoved -= listener;

    private void NotifyChanged(T value)
    {
        OnChanged?.Invoke(value);
        OnChangedNoValue?.Invoke();
    }

    private static T ConvertItem(object? value)
    {
        if (value is T typedValue)
            return typedValue;

        if (value is null && default(T) is null)
            return default!;

        throw new ArgumentException($"Value must be of type {typeof(T)}.", nameof(value));
    }

    private static bool IsCompatibleObject(object? value)
    {
        if (value is T)
            return true;

        return value is null && default(T) is null;
    }
}
