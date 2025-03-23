namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class StylePropertyAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}