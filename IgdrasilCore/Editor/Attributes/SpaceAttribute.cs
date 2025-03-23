namespace IgdrasilEngine.Editor.Attributes;

[AttributeUsage(AttributeTargets.Field)]
public class SpaceAttribute(float size = 1) : ShowInInspectorAttribute
{
    public readonly float Size = size;
}