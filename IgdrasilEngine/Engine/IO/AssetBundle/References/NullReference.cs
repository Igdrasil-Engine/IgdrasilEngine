namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

public class NullReference : IReference
{
    public object? Get(Type type, Func<Guid, object> deserialize)
    {
        return null;
    }
}