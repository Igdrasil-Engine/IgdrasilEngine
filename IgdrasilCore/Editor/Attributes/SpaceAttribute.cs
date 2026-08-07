namespace IgdrasilEngine.Editor.Attributes
{
    /// <summary>
    /// Атрибут для добавления отступа в инспекторе редактора
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class SpaceAttribute : ShowInInspectorAttribute
    {
        /// <summary>
        /// Размер отступа
        /// </summary>
        public readonly float Size;

        /// <summary>
        /// Атрибут для добавления отступа в инспекторе редактора
        /// </summary>
        /// <param name="size">Размер отступа</param>
        public SpaceAttribute(float size = 1)
        {
            Size = size;
        }
    }
}