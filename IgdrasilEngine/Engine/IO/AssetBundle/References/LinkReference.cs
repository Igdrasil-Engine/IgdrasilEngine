using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

public class LinkReference : IReference
{
    [SerializableField] public Guid GUID { get; set; }

    public LinkReference(Guid guid)
    {
        GUID = guid;
    }


    public object? Get(Type type, Func<Guid, object> deserialize)
    {
        return typeof(Guid).IsAssignableFrom(type) ? GUID : deserialize.Invoke(GUID);
    }

    protected bool Equals(LinkReference other)
    {
        return GUID.Equals(other.GUID);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((LinkReference)obj);
    }

    public override int GetHashCode()
    {
        return GUID.GetHashCode();
    }
}