namespace IgdrasilEngine.Engine.IO.Container.References;

public class NullReference : Reference
{
    public object? Get(Func<Guid, object> deserialize)
    {
        return null;
    }
}