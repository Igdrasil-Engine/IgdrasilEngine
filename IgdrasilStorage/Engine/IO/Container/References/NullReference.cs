namespace IgdrasilEngine.Engine.IO.Container.References;

public class NullReference : Reference
{
    public object? Get(Type type, Func<Guid, object> deserialize)
    {
        return null;
    }
}