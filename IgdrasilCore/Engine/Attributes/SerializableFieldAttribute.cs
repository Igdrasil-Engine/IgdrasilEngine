namespace IgdrasilEngine.Engine.Attributes;
/// <summary>
/// Атрибут, указывающий, что поле или свойство должно быть сериализовано.
/// </summary>
/// <param name="name">Имя, под которым поле или свойство будет сериализовано</param>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SerializableFieldAttribute(string? name = null) : Attribute
{
    /// <summary>
    /// Имя для сериализации, если не указано, будет использоваться имя поля или свойства.
    /// </summary>
    public string? Name { get; } = name;
}