namespace IgdrasilEngine.Editor.Attributes;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class ShowInInspectorAttribute(bool editable = true) : Attribute
{
    public bool Editable { get; } = editable;
}