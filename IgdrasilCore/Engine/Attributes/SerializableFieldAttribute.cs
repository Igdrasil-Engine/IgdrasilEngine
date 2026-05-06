namespace IgdrasilEngine.Engine.Attributes
{
    /// <summary>
    /// Атрибут, указывающий, что поле или свойство должно быть сериализовано.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class SerializableFieldAttribute : Attribute
    {
        /// <summary>
        /// Атрибут, указывающий, что поле или свойство должно быть сериализовано.
        /// </summary>
        /// <param name="name">Имя, под которым поле или свойство будет сериализовано</param>
        public SerializableFieldAttribute(string? name = null)
        {
            Name = name;
        }

        /// <summary>
        /// Имя для сериализации, если не указано, будет использоваться имя поля или свойства.
        /// </summary>
        public string? Name { get; }
    }
}