namespace IgdrasilEngine.Editor.Attributes;

/// <summary>
/// Атрибут для добавления отступа в инспекторе редактора
/// </summary>
/// <param name="size">Размер отступа</param>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SpaceAttribute(float size = 1) : ShowInInspectorAttribute
{
    /// <summary>
    /// Размер отступа
    /// </summary>
    public readonly float Size = size;
}