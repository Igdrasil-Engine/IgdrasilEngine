namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class StylePropertyAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}