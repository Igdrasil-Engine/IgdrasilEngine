namespace IgdrasilEngine.Engine.Graphics.Buffers;

public class Buffer<T>
{
    private readonly Dictionary<string, T> _shaders = new();

    public T this[string name]
    {
        get => _shaders[name];
        protected internal set => _shaders[name] = value;
    }

    public bool Contains(string name)
    {
        return _shaders.ContainsKey(name);
    }

    protected internal bool Remove(string name)
    {
        return _shaders.Remove(name);
    }
}