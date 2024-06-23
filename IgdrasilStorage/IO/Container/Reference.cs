namespace IgdrasilEngine.Engine.IO.Container;

public interface Reference
{
    public object? Get(Type type, Func<Guid, object> deserialize);
}