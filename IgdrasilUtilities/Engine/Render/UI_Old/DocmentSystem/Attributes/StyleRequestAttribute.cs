namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class StyleRequestAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}