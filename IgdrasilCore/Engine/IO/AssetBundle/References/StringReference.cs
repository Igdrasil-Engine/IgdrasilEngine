using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;
using static System.Text.Encoding;
using Convert = System.Convert;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

public class StringReference : IReference
{
    [SerializableField] public string Value { get; set; }

    public StringReference(string value)
    {
        Value = value;
    }
    
    public object? Get(Type type, Func<Guid, object> deserialize)
    {
        if (typeof(byte[]).IsAssignableFrom(type)) 
            return CompressionHelper.DeflateDecompress(Convert.FromBase64String(Value));
        if (typeof(Enum).IsAssignableFrom(type)) 
            return Enum.Parse(type, Value);
        if (typeof(Type) == type) 
            return Type.GetType(UTF8.GetString(Convert.FromBase64String(Value)));
        return Value;
    }

    protected bool Equals(StringReference other)
    {
        return Value == other.Value;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((StringReference)obj);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }
}