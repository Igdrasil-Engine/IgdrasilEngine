namespace IgdrasilEngine.Engine.Utils.Structures;

public class ScalableArray<T>(int startBatch, float scalingFactor = 2)
{
    public float ScalingFactor { get; } = scalingFactor;
    public T[] Buffer { get; private set; } = new T[startBatch];
    public int Count { get; private set; } = 0;

    public event Action? OnResize;

    
    
    public bool TryAdd(T item)
    {
        if (Count == Buffer.Length) return false;
        Buffer[Count] = item;
        Count++;
        return true;
    }
    public int TryAddRange(IEnumerable<T> range) => range.Count(TryAdd);

    public void Add(T item)
    {
        if (TryAdd(item)) return;
        Expand();
        TryAdd(item);
    }

    public void AddRange(IEnumerable<T> range)
    {
        var count = range.Count();
        while (Count + count >= Buffer.Length) Expand();
        TryAddRange(range);
    }

    public void FillAfter(int count, Func<T> generator)
    {
        while (Count + count >= Buffer.Length) Expand();
        for (var i = 0; i < count; i++) TryAdd(generator());
    }

    public void RemoveSafe(int index)
    {
        Count--;
        for (var i = index; i < Count; i++) 
            Buffer[i] = Buffer[i + 1];
    }
    public void RemoveFast(int index)
    {
        (Buffer[index], Buffer[Count]) = (Buffer[Count], Buffer[index]);
        Count--;
    }
    
    public void Expand()
    {
        var newSize = (int)(Count * ScalingFactor);
        var old = Buffer;
        Buffer = new T[newSize];
        old.CopyTo(Buffer, 0);
        OnResize?.Invoke();
    }

    public bool Shrink()
    {
        var newSize = (int)(Count / ScalingFactor);
        if (Count > newSize) return false;
        var old = Buffer;
        Buffer = new T[newSize];
        Array.Copy(old, 0, Buffer, 0, Count);
        OnResize?.Invoke();
        return true;
    }
}