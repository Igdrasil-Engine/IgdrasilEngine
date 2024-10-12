namespace IgdrasilEngine.Editor.Attributes;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class ShowInInspectorAttribute : Attribute
{
    public ShowInInspectorAttribute(bool editable = true)
    {
        Editable = editable;
    }

    public bool Editable { get; }
}