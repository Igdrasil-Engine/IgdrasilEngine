namespace IgdrasilEngine.Engine.IO.Container.References;

public class LinkReference : Reference
{
    public Guid GUID { get; }

    public LinkReference(Guid guid)
    {
        GUID = guid;
    }


    public object? Get(Type type, Func<Guid, object> deserialize)
    {
        return deserialize.Invoke(GUID);
    }
}