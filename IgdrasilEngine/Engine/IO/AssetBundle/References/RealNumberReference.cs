using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

public class RealNumberReference : IReference
{
    [SerializableField] public double Value { get; set; }
    public float ToFloat => (float) Value;

    public RealNumberReference(double value)
    {
        Value = value;
    }


    public object Get(Type type, Func<Guid, object> deserialize)
    {
        return Convert.ChangeType(Value, type);
    }

    protected bool Equals(RealNumberReference other)
    {
        return Value.Equals(other.Value);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((RealNumberReference)obj);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }
}