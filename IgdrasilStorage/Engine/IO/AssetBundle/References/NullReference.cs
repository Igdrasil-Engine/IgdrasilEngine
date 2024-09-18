using IgdrasilEngine.Engine.IO.Container;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

public class NullReference : Reference
{
    public object? Get(Type type, Func<Guid, object> deserialize)
    {
        return null;
    }
}