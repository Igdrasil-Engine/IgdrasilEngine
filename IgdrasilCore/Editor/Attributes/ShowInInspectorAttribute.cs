namespace IgdrasilEngine.Editor.Attributes
{
    /// <summary>
    /// Атрибут для отображения поля или свойства в инспекторе редактора
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class ShowInInspectorAttribute : Attribute
    {
        /// <summary>
        /// Атрибут для отображения поля или свойства в инспекторе редактора
        /// </summary>
        /// <param name="editable">Определяет, можно ли редактировать поле или свойство в инспекторе</param>
        public ShowInInspectorAttribute(bool editable = true)
        {
            Editable = editable;
        }

        /// <summary>
        /// Определяет, можно ли редактировать поле или свойство в инспекторе
        /// </summary>
        public bool Editable { get; }
    }
}