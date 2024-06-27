namespace IgdrasilEngine.Engine.IO.Container.References;

public class SignedNumberReference : Reference
{
    public long Value { get; }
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
}