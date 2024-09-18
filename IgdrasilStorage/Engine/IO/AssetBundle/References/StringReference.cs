using IgdrasilEngine.Engine.IO.Container;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

public class StringReference : Reference
{
    public string Value { get; }

    public StringReference(string value)
    {
        Value = value;
    }


    public object? Get(Type type, Func<Guid, object> deserialize)
    {
        if (type == typeof(byte[])) 
            return Compression.Decompress(Convert.FromBase64String(Value));
        if (type == typeof(Enum)) 
            return Enum.Parse(type, Value);
        
        return Value;
    }
}