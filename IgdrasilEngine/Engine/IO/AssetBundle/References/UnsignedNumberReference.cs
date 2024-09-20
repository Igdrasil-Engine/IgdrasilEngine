using IgdrasilEngine.Engine.IO.Container;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

public class UnsignedNumberReference : Reference
{
    public ulong Value { get; }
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
}