namespace IgdrasilEngine.Editor.Attributes
{
    /// <summary>
    /// Атрибут для добавления заголовка в инспекторе редактора
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class HeaderAttribute : ShowInInspectorAttribute
    {
        /// <summary>
        /// Заголовок
        /// </summary>
        public readonly string Header;

        /// <summary>
        /// Атрибут для добавления заголовка в инспекторе редактора
        /// </summary>
        /// <param name="header">Заголовок</param>
        public HeaderAttribute(string header)
        {
            Header = header;
        }
    }
}