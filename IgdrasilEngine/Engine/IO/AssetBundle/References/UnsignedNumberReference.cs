using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

public class UnsignedNumberReference : IReference
{
    [SerializableField] public ulong Value { get; set; }
    public uint ToInt => (uint) Value;
    public ushort ToShort => (ushort) Value;
    public byte ToByte => (byte) Value;

    public UnsignedNumberReference(ulong value)
    {
        Value = value;
    }


    public object Get(Type type, Func<Guid, object> deserialize)
    {
        return Convert.ChangeType(Value, type);
    }

    protected bool Equals(UnsignedNumberReference other)
    {
        return Value == other.Value;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((UnsignedNumberReference)obj);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }
}