namespace IgdrasilEngine.Engine.IO.AssetBundle;

public interface IReference
{
    public object? Get(Type type, Func<Guid, object> deserialize);
}