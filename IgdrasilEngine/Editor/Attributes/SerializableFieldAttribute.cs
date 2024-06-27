namespace IgdrasilEngine.Editor.Attributes;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SerializableFieldAttribute : Attribute
{
    public string? Name { get; }

    public SerializableFieldAttribute(string? name = null)
    {
        Name = name;
    }
}