namespace IgdrasilEngine.Engine.UI.DocmentSystem.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class StyleRequestAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}