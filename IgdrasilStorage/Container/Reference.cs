namespace IgdrasilEngine.Engine.IO.Container;

public interface Reference
{
    public object? Get(Func<Guid, object> deserialize);
}