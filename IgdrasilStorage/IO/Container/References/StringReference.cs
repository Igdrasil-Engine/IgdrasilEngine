namespace IgdrasilEngine.Engine.IO.Container.References;

public class StringReference : Reference
{
    public string Value { get; }

    public StringReference(string value)
    {
        Value = value;
    }


    public object? Get(Type type, Func<Guid, object> deserialize)
    {
        return Value;
    }
}