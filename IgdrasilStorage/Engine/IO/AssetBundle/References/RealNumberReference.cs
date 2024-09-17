using IgdrasilEngine.Engine.IO.Container;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

public class RealNumberReference : Reference
{
    public double Value { get; }
    public float ToFloat => (float) Value;

    public RealNumberReference(double value)
    {
        Value = value;
    }


    public object Get(Type type, Func<Guid, object> deserialize)
    {
        return Convert.ChangeType(Value, type);
    }
}