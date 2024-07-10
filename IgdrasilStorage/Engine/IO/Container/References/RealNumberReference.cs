namespace IgdrasilEngine.Engine.IO.Container.References;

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