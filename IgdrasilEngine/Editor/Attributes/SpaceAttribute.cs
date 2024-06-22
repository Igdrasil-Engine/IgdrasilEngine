namespace IgdrasilEngine.Editor.Attributes;

[AttributeUsage(AttributeTargets.Field)]
public class SpaceAttribute : ShowInInspectorAttribute
{
    public readonly float Size;

    public SpaceAttribute(float size = 1)
    {
        Size = size;
    }
}