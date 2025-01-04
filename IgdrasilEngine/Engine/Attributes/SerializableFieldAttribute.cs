namespace IgdrasilEngine.Engine.Attributes;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SerializableFieldAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}