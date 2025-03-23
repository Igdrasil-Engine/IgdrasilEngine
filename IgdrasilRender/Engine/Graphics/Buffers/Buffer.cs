namespace IgdrasilEngine.Engine.Graphics.Buffers;

public class Buffer<T>
{
    private readonly Dictionary<string, T> _buffer = new();

    public T this[string name]
    {
        get => _buffer[name];
        protected internal set => _buffer[name] = value;
    }

    public bool Contains(string name)
    {
        return _buffer.ContainsKey(name);
    }

    protected internal bool Remove(string name)
    {
        return _buffer.Remove(name);
    }
}