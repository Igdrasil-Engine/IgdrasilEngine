using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

public class SignedNumberReference : IReference
{
    [SerializableField] public long Value { get; set; }
    public int ToInt => (int) Value;
    public short ToShort => (short) Value;
    public sbyte ToByte => (sbyte) Value;

    public SignedNumberReference(long value)
    {
        Value = value;
    }


    public object Get(Type type, Func<Guid, object> deserialize)
    {
        return Convert.ChangeType(Value, type);
    }

    protected bool Equals(SignedNumberReference other)
    {
        return Value == other.Value;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((SignedNumberReference)obj);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }
}