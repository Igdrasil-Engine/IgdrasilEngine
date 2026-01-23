namespace IgdrasilEngine.Editor.Attributes;

/// <summary>
/// Атрибут для отображения поля или свойства в инспекторе редактора
/// </summary>
/// <param name="editable">Определяет, можно ли редактировать поле или свойство в инспекторе</param>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class ShowInInspectorAttribute(bool editable = true) : Attribute
{
    /// <summary>
    /// Определяет, можно ли редактировать поле или свойство в инспекторе
    /// </summary>
    public bool Editable { get; } = editable;
}