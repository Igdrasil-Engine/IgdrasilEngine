namespace IgdrasilEngine.Editor.Attributes;

/// <summary>
/// Атрибут для добавления заголовка в инспекторе редактора
/// </summary>
/// <param name="header">Заголовок</param>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class HeaderAttribute(string header) : ShowInInspectorAttribute
{
    /// <summary>
    /// Заголовок
    /// </summary>
    public readonly string Header = header;
}