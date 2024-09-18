using IgdrasilEngine.Engine.IO.Container;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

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